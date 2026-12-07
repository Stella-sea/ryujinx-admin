using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40, Pack = 8)]
    struct SaveDataCreationInfo
    {
        public LibHac.Fs.SaveDataCreationInfo LibHac;
    }
}
