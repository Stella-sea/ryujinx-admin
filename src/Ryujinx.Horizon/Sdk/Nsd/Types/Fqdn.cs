using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nsd.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x100)]
    public struct Fqdn
    {
        private Array256<byte> _data;
        
        public Span<byte> Data => _data.AsSpan();
    }
}
