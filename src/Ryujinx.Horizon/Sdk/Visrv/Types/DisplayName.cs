using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Visrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x40)]
    public struct DisplayName
    {
        public Array64<byte> Buffer;
    }
}
