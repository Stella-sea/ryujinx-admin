using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Nifm.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0xc2)]
    struct IpSettingData
    {
        public IpAddressSetting IpAddressSetting;
        public DnsSetting DnsSetting;
        public ProxySetting ProxySetting;
        public short Mtu;
    }
}
