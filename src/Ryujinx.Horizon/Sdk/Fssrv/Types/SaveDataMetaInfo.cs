using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10, Pack = 8)]
    struct SaveDataMetaInfo
    {
        public LibHac.Fs.SaveDataMetaInfo LibHac;
    }
}
