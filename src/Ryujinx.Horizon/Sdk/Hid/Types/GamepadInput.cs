using Ryujinx.Horizon.Sdk.Hid.Types.Npad;

namespace Ryujinx.Horizon.Sdk.Hid.Types
{
    public struct GamepadInput
    {
        public PlayerIndex PlayerId;
        public ControllerKeys Buttons;
        public AnalogStickState LStick;
        public AnalogStickState RStick;
    }
}
