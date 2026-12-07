using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Clkrst
{
    interface IClkrstManager : IServiceObject
    {
        public PcvResult OpenSession(DeviceCode deviceCode, uint unknown, out IClkrstSession session);
        public PcvResult GetClkrstStateTableUpdateEvent(out int eventHandle);
        public PcvResult GetClkrstStateTableCount(out uint maxCount);
    }
}
