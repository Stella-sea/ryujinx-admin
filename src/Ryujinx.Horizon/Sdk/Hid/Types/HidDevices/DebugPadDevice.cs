using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Common;
using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.DebugPad;
using Ryujinx.Horizon.Services.Hid;

namespace Ryujinx.Horizon.Sdk.Hid.Types.HidDevices
{
    public class DebugPadDevice : BaseDevice
    {
        public DebugPadDevice(bool active) : base(active) { }

        public void Update()
        {
            ref RingLifo<DebugPadState> lifo = ref HidService.HidImpl.SharedMemory.DebugPad;

            ref DebugPadState previousEntry = ref lifo.GetCurrentEntryRef();

            DebugPadState newState = new();

            if (Active)
            {
                // TODO: This is a debug device only present in dev environment, do we want to support it?
            }

            newState.SamplingNumber = previousEntry.SamplingNumber + 1;

            lifo.Write(ref newState);
        }
    }
}
