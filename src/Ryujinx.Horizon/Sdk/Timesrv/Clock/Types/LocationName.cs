using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Common;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x24)]
    public struct LocationName
    {
        private Array36<byte> _nameBytes;

        public LocationName(string name)
        {
            Encoding.ASCII.GetBytes(name, 0, int.Min(0x24, name.Length)).AsSpan().CopyTo(_nameBytes.AsSpan());
        }

        public string GetNameString()
        {
            return StringUtils.ReadAsciiString(_nameBytes.AsSpan(), out _);
        }
    }
}
