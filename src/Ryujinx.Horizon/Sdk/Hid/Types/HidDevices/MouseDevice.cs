using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Mouse;
using Ryujinx.Horizon.Services.Hid;

namespace Ryujinx.Horizon.Sdk.Hid.Types.HidDevices
{
    public class MouseDevice : BaseDevice
    {
        public MouseDevice(bool active) : base(active) { }

        public void Update(int mouseX, int mouseY, uint buttons = 0, int scrollX = 0, int scrollY = 0, bool connected = false)
        {
            ref RingLifo<MouseState> lifo = ref HidService.HidImpl.SharedMemory.Mouse;

            ref MouseState previousEntry = ref lifo.GetCurrentEntryRef();

            MouseState newState = new()
            {
                SamplingNumber = previousEntry.SamplingNumber + 1,
            };

            if (Active)
            {
                newState.Buttons = (MouseButton)buttons;
                newState.X = mouseX;
                newState.Y = mouseY;
                newState.DeltaX = mouseX - previousEntry.X;
                newState.DeltaY = mouseY - previousEntry.Y;
                newState.WheelDeltaX = scrollX;
                newState.WheelDeltaY = scrollY;
                newState.Attributes = connected ? MouseAttribute.IsConnected : MouseAttribute.None;
            }

            lifo.Write(ref newState);
        }
    }
}
