using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Spl.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10, Pack = 0x10)]
    public struct AccessKey
    {
        public LibHac.Spl.AccessKey LibHac;
    }
}
