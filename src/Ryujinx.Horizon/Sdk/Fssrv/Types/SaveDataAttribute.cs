using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40, Pack = 8)]
    public struct SaveDataAttribute
    {
        public LibHac.Fs.SaveDataAttribute LibHac;
    }
}
