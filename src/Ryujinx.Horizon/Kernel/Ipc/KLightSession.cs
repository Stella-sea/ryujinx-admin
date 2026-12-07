using Ryujinx.Horizon.Kernel.Common;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KLightSession : KAutoObject
    {
        public KLightServerSession ServerSession { get; }
        public KLightClientSession ClientSession { get; }

        public KLightSession()
        {
            ServerSession = new KLightServerSession(this);
            ClientSession = new KLightClientSession(this);
        }
    }
}
