using Ryujinx.Horizon.Sdk.Lr;
using Ryujinx.Horizon.Sdk.Ncm;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ncm.Ipc
{
    partial class LocationResolverManager : ILocationResolverManager
    {
        [CmifCommand(0)]
        // OpenLocationResolver(StorageId storageId) -> object<nn::lr::ILocationResolver>
        public NcmResult OpenLocationResolver(StorageId storageId, out ILocationResolver resolver)
        {
            resolver = new LocationResolver(storageId);

            return NcmResult.Success;
        }
    }
}
