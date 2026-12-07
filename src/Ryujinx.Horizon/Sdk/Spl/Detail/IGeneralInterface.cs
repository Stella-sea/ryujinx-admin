using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Spl.Types;

namespace Ryujinx.Horizon.Sdk.Spl.Detail
{
    interface IGeneralInterface : IServiceObject
    {
        public SplResult GetConfig(ConfigItem configItem, out ulong configValue);
    }
}
