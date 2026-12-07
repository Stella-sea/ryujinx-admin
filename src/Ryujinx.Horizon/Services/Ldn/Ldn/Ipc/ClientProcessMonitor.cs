using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Ldn.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ldn.Ldn.Ipc
{
    partial class ClientProcessMonitor : IClientProcessMonitor
    {
        [CmifCommand(0)] // 18.0.0+
        // RegisterClient(u64 pid_placeholder, pid)
        public LdnResult RegisterClient([ClientProcessId] ulong pid, ulong pidPlaceholder)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceLdn);

            return LdnResult.Success;
        }
    }
}
