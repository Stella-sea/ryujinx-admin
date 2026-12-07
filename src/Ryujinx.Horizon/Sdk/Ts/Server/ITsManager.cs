using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Ts.Types;

namespace Ryujinx.Horizon.Sdk.Ts.Server
{
    interface ITsManager : IServiceObject
    {
        Result GetTemperatureRange(out int minimumTemperature, out int maximumTemperature, Location location);
        Result GetTemperature(out int temperature, Location location);
        Result SetMeasurementMode(Location location, byte measurementMode);
        Result GetTemperatureMilliC(out int temperatureMilliC, Location location);
        Result OpenSession(out ISession session, DeviceCode deviceCode);
    }
}
