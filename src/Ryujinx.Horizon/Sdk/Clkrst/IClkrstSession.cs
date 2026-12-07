using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Clkrst
{
    interface IClkrstSession : IServiceObject
    {
        public PcvResult SetClockRate(uint clockRate);
        public PcvResult GetClockRate(out uint clockRate);
    }
}
