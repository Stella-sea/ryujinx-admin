using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types.Vibration;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Hid.Hid.Ipc
{
    partial class ActiveVibrationDeviceList : IActiveVibrationDeviceList
    {
        [CmifCommand(0)]
        // ActivateVibrationDevice(nn::hid::VibrationDeviceHandle)
        public HidResult ActivateVibrationDevice(VibrationDeviceHandle vibrationDeviceHandle)
        {

            return HidResult.Success;
        }
    }
}
