using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Psm;
using Ryujinx.Horizon.Sdk.Psm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ptm.Psm.Ipc
{
    partial class PsmServer : IPsmServer
    {
        [CmifCommand(0)]
        // GetBatteryChargePercentage() -> u32
        public PsmResult GetBatteryChargePercentage(out int percentage)
        {
            percentage = 100;

            Logger.Stub?.PrintStub(LogClass.ServicePsm, new { percentage });

            return PsmResult.Success;
        }

        [CmifCommand(1)]
        // GetChargerType() -> u32
        public PsmResult GetChargerType(out ChargerType chargerType)
        {
            chargerType = ChargerType.ChargerOrDock;

            Logger.Stub?.PrintStub(LogClass.ServicePsm, new { chargerType });

            return PsmResult.Success;
        }

        [CmifCommand(7)]
        // OpenSession() -> IPsmSession
        public PsmResult OpenSession(out IPsmSession session)
        {
            session = new PsmSession();

            return PsmResult.Success;
        }
    }
}
