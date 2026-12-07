using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Services.LogManager.Ipc;

namespace Ryujinx.Horizon.Sdk.Lm
{
    interface ILogService : IServiceObject
    {
        Result OpenLogger(out LmLogger logger, ulong pid);
    }
}
