using LibHac.Common;
using LibHac.Fs;
using LibHac.Fs.Fsa;
using LibHac.Loader;
using LibHac.Ns;
using LibHac.Tools.FsSystem;
using Ryujinx.Common.Configuration;
using Ryujinx.Common.Logging;
using Ryujinx.Graphics.Gpu;
using Ryujinx.HLE.HOS;
using Ryujinx.Horizon;
using Ryujinx.Horizon.Sdk.Ldr.Types.Executables;
using Ryujinx.Memory;
using System;
using System.Linq;
using static Ryujinx.HLE.HOS.ModLoader;

namespace Ryujinx.HLE.Loaders.Processes.Extensions
{
    static class FileSystemExtensions
    {
        public static MetaLoader GetNpdm(this IFileSystem fileSystem)
        {
            MetaLoader metaLoader = new();

            if (fileSystem == null || !fileSystem.FileExists(ProcessConst.MainNpdmPath))
            {
                Logger.Warning?.Print(LogClass.Loader, "NPDM file not found, using default values!");

                metaLoader.LoadDefault();
            }
            else
            {
                metaLoader.LoadFromFile(fileSystem);
            }

            return metaLoader;
        }

        public static ProcessResult Load(this IFileSystem exeFs, BlitStruct<ApplicationControlProperty> nacpData, MetaLoader metaLoader, byte programIndex, bool isHomebrew = false)
        {
            ulong programId = metaLoader.ProgramId;

            // Replace the whole ExeFs partition by the modded one.
            if (((ModLoader)Switch.Current.FileSystem.ModLoader).ReplaceExefsPartition(programId, ref exeFs))
            {
                metaLoader = null;
            }

            // Reload the MetaLoader in case of ExeFs partition replacement.
            metaLoader ??= exeFs.GetNpdm();

            NsoExecutable[] nsoExecutables = new NsoExecutable[ProcessConst.ExeFsPrefixes.Length];

            for (int i = 0; i < nsoExecutables.Length; i++)
            {
                string name = ProcessConst.ExeFsPrefixes[i];

                if (!exeFs.FileExists($"/{name}"))
                {
                    continue; // File doesn't exist, skip.
                }

                Logger.Info?.Print(LogClass.Loader, $"Loading {name}...");

                using UniqueRef<IFile> nsoFile = new();

                exeFs.OpenFile(ref nsoFile.Ref, $"/{name}".ToU8Span(), OpenMode.Read).ThrowIfFailure();

                nsoExecutables[i] = new NsoExecutable(nsoFile.Release().AsStorage(), name);
            }

            // ExeFs file replacements.
            ModLoadResult modLoadResult = ((ModLoader)Switch.Current.FileSystem.ModLoader).ApplyExefsMods(programId, nsoExecutables);

            // Take the Npdm from mods if present.
            if (modLoadResult.Npdm != null)
            {
                metaLoader = modLoadResult.Npdm;
            }

            // Collect the Nsos, ignoring ones that aren't used.
            nsoExecutables = nsoExecutables.Where(x => x != null).ToArray();

            // Apply Nsos patches.
            ((ModLoader)Switch.Current.FileSystem.ModLoader).ApplyNsoPatches(programId, nsoExecutables);

            string programName = string.Empty;

            if (!isHomebrew && programId > 0x010000000000FFFF)
            {
                programName = nacpData.Value.Title[(int)Switch.Current.System.State.DesiredTitleLanguage].NameString.ToString();

                if (string.IsNullOrWhiteSpace(programName))
                {
                    foreach (ApplicationControlProperty.ApplicationTitle appTitle in nacpData.Value.Title)
                    {
                        if (appTitle.Name[0] != 0)
                            continue;

                        programName = appTitle.NameString.ToString();
                    }
                }
            }

            // Initialize GPU.
            GraphicsConfig.TitleId = programId.ToString("X16");
            Switch.Current.Gpu.HostInitalized.Set();

            if (!MemoryBlock.SupportsFlags(MemoryAllocationFlags.ViewCompatible) && 
                Switch.Current.Config.MemoryManagerMode != MemoryManagerMode.SoftwarePageTable)
            {
                throw new Exception("Invalid configuration: OS Does not support current memory manager mode!");
            }

            ProcessResult processResult = ProcessLoaderHelper.LoadNsos(
                metaLoader,
                nacpData,
                Switch.Current.Config.EnablePptc,
                modLoadResult.Hash,
                true,
                programName,
                programId,
                programIndex,
                null,
                nsoExecutables);

            return processResult;
        }
    }
}
