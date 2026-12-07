using Ryujinx.Horizon.Sdk.Psm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Psm
{
    interface IPsmServer : IServiceObject
    {
        public PsmResult GetBatteryChargePercentage(out int percentage);
        public PsmResult GetChargerType(out ChargerType chargerType);
        public PsmResult OpenSession(out IPsmSession session);
    }
}
