using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KSession : KAutoObject
    {
        private ChannelState _state;
        private readonly bool _hasBeenInitialized;
        private readonly KClientPort _port;
        private readonly string _name;
        private readonly KProcess _process;
        
        public KServerSession Server { get; }
        public KClientSession Client { get; }

        public KSession(KClientPort parentPort = null, string name = null)
        {
            Open();

            Server = new KServerSession(this);
            Client = new KClientSession(this);

            _state = ChannelState.Normal;
            _name = name;

            _process = Horizon.GetCurrentProcess();
            _process.Open();
            
            _port = parentPort;
            
            parentPort?.Open();

            _hasBeenInitialized = true;
        }

        public Result OnRequest(KSessionRequest request)
        {
            return Server.OnRequest(request);
        }

        public bool IsServerClosed()
        {
            return _state != ChannelState.Normal;
        }
        
        public bool IsClientClosed()
        {
            return _state != ChannelState.Normal;
        }

        public void OnClientClosed()
        {
            if (_state == ChannelState.Normal)
            {
                _state = ChannelState.ClientClosed;

                Server.CancelAllRequestsClientDisconnected();
            }
        }

        public void OnServerClosed()
        {
            if (_state == ChannelState.Normal)
            {
                _state = ChannelState.ServerClosed;
            }
        }

        protected override void Destroy()
        {
            if (_hasBeenInitialized)
            {
                if (_port != null)
                {
                    _port.Disconnect();
                    _port.Close();
                }

                _process.ResourceLimit?.Release(LimitableResource.Session, 1);
                _process.Close();
            }
        }
    }
}
