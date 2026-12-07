using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sm.Types;

namespace Ryujinx.Horizon.Sdk.Sm.Detail
{
    interface IUserService : IServiceObject
    {
        Result RegisterClient(ulong clientProcessId);
        Result GetServiceHandle(out int handle, ServiceName name);
        Result RegisterService(out int handle, ServiceName name, int maxSessions, bool isLight);
        Result UnregisterService(ServiceName name);
    }
}
