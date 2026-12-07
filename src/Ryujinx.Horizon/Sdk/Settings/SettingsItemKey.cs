using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Settings
{
    [StructLayout(LayoutKind.Sequential, Size = 0x48)]
    struct SettingsItemKey
    {
        private Array72<byte> _data;
        
        public Span<byte> Data => _data.AsSpan();
    }
}
