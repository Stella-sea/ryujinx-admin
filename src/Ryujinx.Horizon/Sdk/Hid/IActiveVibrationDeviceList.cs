using Ryujinx.Horizon.Sdk.Hid.Types.Vibration;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Hid
{
    interface IActiveVibrationDeviceList : IServiceObject
    {
        public HidResult ActivateVibrationDevice(VibrationDeviceHandle vibrationDeviceHandle);
    }
}
