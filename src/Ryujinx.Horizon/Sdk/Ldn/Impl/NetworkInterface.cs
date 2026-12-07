using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Ldn.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using System;
using System.Net;

namespace Ryujinx.Horizon.Sdk.Ldn.Impl
{
    internal class NetworkInterface : IDisposable
    {
        public LdnResult NifmState { get; set; }
        public SystemEventType StateChangeEvent;

        private NetworkState _state;

        public NetworkInterface()
        {
            // TODO(Ac_K): Determine where the internal state is set.
            NifmState = LdnResult.Success;
            Os.CreateSystemEvent(out StateChangeEvent, EventClearMode.AutoClear, interProcess: true);

            _state = NetworkState.None;
        }

        public LdnResult Initialize(int unknown, int version, IPAddress ipv4Address, IPAddress subnetMaskAddress)
        {
            // TODO(Ac_K): Call nn::nifm::InitializeSystem().
            //             If the call failed, it returns the result code.
            //             If the call succeed, it signal and clear an event then start a new thread named nn.ldn.NetworkInterfaceMonitor.

            Logger.Stub?.PrintStub(LogClass.ServiceLdn, new { version });

            // NOTE: Since we don't support ldn for now, we can return this following result code to make it disabled.
            return LdnResult.DeviceDisabled;
        }

        public LdnResult GetState(out NetworkState state)
        {
            // Return LdnResult.InvalidArgument if _state is null, doesn't occur in our case.

            state = _state;

            return LdnResult.Success;
        }

        public LdnResult Finalize()
        {
            // TODO(Ac_K): Finalize nifm service then kill the thread named nn.ldn.NetworkInterfaceMonitor.

            _state = NetworkState.None;

            Os.SignalSystemEvent(ref StateChangeEvent);
            Os.ClearSystemEvent(ref StateChangeEvent);

            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref StateChangeEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
