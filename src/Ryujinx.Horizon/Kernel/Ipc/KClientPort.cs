using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KClientPort : KSynchronizationObject
    {
        private int _sessionsCount;
        private readonly int _maxSessions;

        private readonly KPort _parent;

        public bool IsLight => _parent.IsLight;

        public KClientPort(KPort parent, int maxSessions)
        {
            _maxSessions = maxSessions;
            _parent = parent;
        }

        public Result Connect(out KClientSession clientSession)
        {
            clientSession = null;

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (currentProcess.ResourceLimit != null &&
               !currentProcess.ResourceLimit.Reserve(LimitableResource.Session, 1))
            {
                return KernelResult.ResLimitExceeded;
            }

            if (!IncrementSessionsCount())
            {
                currentProcess.ResourceLimit?.Release(LimitableResource.Session, 1);

                return KernelResult.SessionCountExceeded;
            }

            KSession session = new(this, _parent.Name);

            Result result = _parent.EnqueueIncomingSession(session.Server);

            if (result != Result.Success)
            {
                session.Client.Close();
                session.Server.Close();

                return result;
            }

            clientSession = session.Client;

            return result;
        }

        public Result ConnectLight(out KLightClientSession clientSession)
        {
            clientSession = null;

            KProcess currentProcess = Horizon.GetCurrentProcess();

            if (currentProcess.ResourceLimit != null &&
               !currentProcess.ResourceLimit.Reserve(LimitableResource.Session, 1))
            {
                return KernelResult.ResLimitExceeded;
            }

            if (!IncrementSessionsCount())
            {
                currentProcess.ResourceLimit?.Release(LimitableResource.Session, 1);

                return KernelResult.SessionCountExceeded;
            }

            KLightSession session = new();

            Result result = _parent.EnqueueIncomingLightSession(session.ServerSession);

            if (result != Result.Success)
            {
                session.ClientSession.Close();
                session.ServerSession.Close();

                return result;
            }

            clientSession = session.ClientSession;

            return result;
        }

        private bool IncrementSessionsCount()
        {
            while (true)
            {
                int currentCount = _sessionsCount;

                if (currentCount < _maxSessions)
                {
                    if (Interlocked.CompareExchange(ref _sessionsCount, currentCount + 1, currentCount) == currentCount)
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
        }

        public void Disconnect()
        {
            KCriticalSection.Enter();

            SignalIfMaximumReached(Interlocked.Decrement(ref _sessionsCount));

            KCriticalSection.Leave();
        }

        private void SignalIfMaximumReached(int value)
        {
            if (value == _maxSessions)
            {
                NotifyAvailable();
            }
        }
    }
}
