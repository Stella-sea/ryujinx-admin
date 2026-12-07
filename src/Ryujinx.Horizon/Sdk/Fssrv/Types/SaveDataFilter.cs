using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x48, Pack = 8)]
    struct SaveDataFilter
    {
        public LibHac.Fs.SaveDataFilter LibHac;
    }
}
