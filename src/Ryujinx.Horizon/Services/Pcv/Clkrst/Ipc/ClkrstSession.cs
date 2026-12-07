using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Clkrst;
using Ryujinx.Horizon.Sdk.Pcv;
using Ryujinx.Horizon.Sdk.Sf;
using System.Linq;

namespace Ryujinx.Horizon.Services.Pcv.Clkrst.Ipc
{
    partial class ClkrstSession : IClkrstSession
    {
        private readonly DeviceCode _deviceCode;
#pragma warning disable IDE0052 // Remove unread private member
        private readonly uint _unknown;
#pragma warning restore IDE0052
        private uint _clockRate;

        private readonly DeviceCode[] _allowedDeviceCodeTable =
        [
            DeviceCode.Cpu,    DeviceCode.Gpu,      DeviceCode.Disp1,    DeviceCode.Disp2,
            DeviceCode.Tsec,   DeviceCode.Mselect,  DeviceCode.Sor1,     DeviceCode.Host1x,
            DeviceCode.Vic,    DeviceCode.Nvenc,    DeviceCode.Nvjpg,    DeviceCode.Nvdec,
            DeviceCode.Ape,    DeviceCode.AudioDsp, DeviceCode.Emc,      DeviceCode.Dsi,
            DeviceCode.SysBus, DeviceCode.XusbSs,   DeviceCode.XusbHost, DeviceCode.XusbDevice,
            DeviceCode.Gpuaux, DeviceCode.Pcie,     DeviceCode.Apbdma,   DeviceCode.Sdmmc1,
            DeviceCode.Sdmmc2, DeviceCode.Sdmmc4
        ];

        public ClkrstSession(DeviceCode deviceCode, uint unknown)
        {
            _deviceCode = deviceCode;
            _unknown = unknown;
        }

        [CmifCommand(7)]
        // SetClockRate(u32 hz)
        public PcvResult SetClockRate(uint clockRate)
        {
            if (!_allowedDeviceCodeTable.Contains(_deviceCode))
            {
                return PcvResult.InvalidArgument;
            }

            _clockRate = clockRate;

            Logger.Stub?.PrintStub(LogClass.ServicePcv, new { _clockRate });

            return PcvResult.Success;
        }

        [CmifCommand(8)]
        // GetClockRate() -> u32 hz
        public PcvResult GetClockRate(out uint clockRate)
        {
            clockRate = 0;
            
            if (!_allowedDeviceCodeTable.Contains(_deviceCode))
            {
                return PcvResult.InvalidArgument;
            }

            clockRate = _clockRate;

            Logger.Stub?.PrintStub(LogClass.ServicePcv, new { _clockRate });

            return PcvResult.Success;
        }
    }
}
