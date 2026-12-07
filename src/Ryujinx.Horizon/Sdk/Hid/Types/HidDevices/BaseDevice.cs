namespace Ryujinx.Horizon.Sdk.Hid.Types.HidDevices
{
    public abstract class BaseDevice
    {
        public bool Active;

        public BaseDevice(bool active)
        {
            Active = active;
        }
    }
}
