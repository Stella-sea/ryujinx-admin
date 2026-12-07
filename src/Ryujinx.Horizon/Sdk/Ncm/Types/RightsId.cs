using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ncm.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x18, Pack = 8)]
    struct RightsId
    {
        public LibHac.Fs.RightsId LibHac;
    }
}
