using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Sdk.Settings.System
{
    [StructLayout(LayoutKind.Sequential, Size = 0x80)]
    public struct DeviceNickName
    {
        private Array128<byte> _data;
        
        public Span<byte> Data => _data.AsSpan();

        public DeviceNickName(string value)
        {
            int bytesWritten = Encoding.ASCII.GetBytes(value, _data.AsSpan());
            if (bytesWritten < 128)
            {
                _data[bytesWritten] = 0;
            }
            else
            {
                _data[127] = 0;
            }
        }
    }
}
