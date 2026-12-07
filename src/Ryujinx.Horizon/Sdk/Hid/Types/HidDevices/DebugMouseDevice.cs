using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugMouse;
using Ryujinx.Horizon.Services.Hid;

namespace Ryujinx.Horizon.Sdk.Hid.Types.HidDevices
{
    public class DebugMouseDevice : BaseDevice
    {
        public DebugMouseDevice(bool active) : base(active) { }

        public void Update()
        {
            ref RingLifo<DebugMouseState> lifo = ref HidService.HidImpl.SharedMemory.DebugMouse;

            ref DebugMouseState previousEntry = ref lifo.GetCurrentEntryRef();

            DebugMouseState newState = new()
            {
                SamplingNumber = previousEntry.SamplingNumber + 1,
            };

            if (Active)
            {
                // TODO: This is a debug device only present in dev environment, do we want to support it?
            }

            lifo.Write(ref newState);
        }
    }
}
