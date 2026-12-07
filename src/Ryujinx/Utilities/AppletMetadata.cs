using LibHac.Common;
using LibHac.Ns;
using LibHac.Tools.FsSystem.NcaUtils;
using Ryujinx.Ava.Systems.AppLibrary;
using Ryujinx.HLE;
using Ryujinx.Horizon.Sdk.Ncm.Impl;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Services.Ncm;

namespace Ryujinx.Ava.Utilities
{
    public readonly struct AppletMetadata
    {
        public string Name { get; }
        public ulong ProgramId { get; }

        public string Version { get; }

        public AppletMetadata(string name, ulong programId, string version = "1.0.0")
        {
            Name = name;
            ProgramId = programId;
            Version = version;
        }

        public string GetContentPath()
            => NcmService.ContentManager.GetInstalledContentPath(ProgramId, StorageId.BuiltInSystem, NcaContentType.Program);

        public bool CanStart(out ApplicationData appData,
            out BlitStruct<ApplicationControlProperty> appControl)
        {
            string contentPath = GetContentPath();
            if (string.IsNullOrEmpty(contentPath))
            {
                appData = null;
                appControl = new BlitStruct<ApplicationControlProperty>(0);
                return false;
            }

            appData = new() { Name = Name, Id = ProgramId, Path = contentPath };
            appControl = StructHelpers.CreateCustomNacpData(Name, Version);
            return true;
        }
    }
}
