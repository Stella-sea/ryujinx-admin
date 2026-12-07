using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Btm
{
    interface IBtmUserCore : IServiceObject
    {
        public BtmResult AcquireBleScanEvent(out bool success, out int handle);
        public BtmResult AcquireBleConnectionEvent(out bool success, out int handle);
        public BtmResult AcquireBleServiceDiscoveryEvent(out bool success, out int handle);
        public BtmResult AcquireBleMtuConfigEvent(out bool success, out int handle);
    }
}
