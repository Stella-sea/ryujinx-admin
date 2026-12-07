using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KPort : KAutoObject
    {
        public KServerPort ServerPort { get; }
        public KClientPort ClientPort { get; }
        public string Name { get; private set; }

        private readonly ChannelState _state;

        public bool IsLight { get; private set; }

        public KPort(int maxSessions, bool isLight, string name)
        {
            ServerPort = new KServerPort(this);
            ClientPort = new KClientPort(this, maxSessions);

            IsLight = isLight;
            Name = name;

            _state = ChannelState.Normal;
        }

        public Result EnqueueIncomingSession(KServerSession session)
        {
            Result result;

            KCriticalSection.Enter();

            if (_state == ChannelState.Normal)
            {
                ServerPort.EnqueueIncomingSession(session);

                result = Result.Success;
            }
            else
            {
                result = KernelResult.PortClosed;
            }

            KCriticalSection.Leave();

            return result;
        }

        public Result EnqueueIncomingLightSession(KLightServerSession session)
        {
            Result result;

            KCriticalSection.Enter();

            if (_state == ChannelState.Normal)
            {
                ServerPort.EnqueueIncomingLightSession(session);

                result = Result.Success;
            }
            else
            {
                result = KernelResult.PortClosed;
            }

            KCriticalSection.Leave();

            return result;
        }
    }
}
