using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Ncm.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x8, Pack = 8)]
    struct ProgramId
    {
        public LibHac.Ncm.ProgramId LibHac;
    }
}
