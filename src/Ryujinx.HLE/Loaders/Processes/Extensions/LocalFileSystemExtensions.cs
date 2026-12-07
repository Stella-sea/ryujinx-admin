using LibHac.Common;
using LibHac.FsSystem;
using LibHac.Loader;
using LibHac.Ncm;
using LibHac.Ns;
using Ryujinx.HLE.HOS;
using Ryujinx.HLE.Loaders.Processes.Extensions;

namespace Ryujinx.HLE.Loaders.Processes
{
    static class LocalFileSystemExtensions
    {
        public static ProcessResult Load(this LocalFileSystem exeFs, string romFsPath = "")
        {
            MetaLoader metaLoader = exeFs.GetNpdm();
            BlitStruct<ApplicationControlProperty> nacpData = new(1);
            ulong programId = metaLoader.ProgramId;

            ((ModLoader)Switch.Current.FileSystem.ModLoader).CollectMods([programId]);

            if (programId != 0)
            {
                ProcessLoaderHelper.EnsureSaveData(new ApplicationId(programId), nacpData);
            }

            ProcessResult processResult = exeFs.Load(nacpData, metaLoader, 0);

            // Load RomFS.
            if (!string.IsNullOrEmpty(romFsPath))
            {
                Switch.Current.FileSystem.LoadRomFs(processResult.ProcessId, romFsPath);
            }

            return processResult;
        }
    }
}
