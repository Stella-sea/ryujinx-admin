using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Omm;
using Ryujinx.Horizon.Sdk.Omm.Detail;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Omm.Omm.Ipc
{
    partial class OperationModeManager : IOperationModeManager
    {
        [CmifCommand(12)] // 3.0.0+
        // GetDefaultDisplayResolutionChangeEvent() -> handle<copy>
        public OmmResult GetDefaultDisplayResolutionChangeEvent([CopyHandle] out int eventHandle)
        {
            // NOTE: Original service calls IOperationModeManager::GetDefaultDisplayResolutionChangeEvent of omm service.
            
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref OmmService.DisplayResolutionChangeEvent);

            Logger.Stub?.PrintStub(LogClass.ServiceAm);

            return OmmResult.Success;
        }
    }
}
