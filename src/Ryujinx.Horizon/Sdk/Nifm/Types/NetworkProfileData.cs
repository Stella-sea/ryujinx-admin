using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nifm.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0x17C)]
    struct NetworkProfileData
    {
        public IpSettingData IpSettingData;
        public UInt128 Uuid;
        public Array64<byte> Name;
        public Array4<byte> Unknown;
        public WirelessSettingData WirelessSettingData;
        public byte Padding;
    }
}
