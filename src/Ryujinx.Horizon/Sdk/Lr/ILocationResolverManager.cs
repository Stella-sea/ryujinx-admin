using Ryujinx.Horizon.Sdk.Ncm;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Lr
{
    interface ILocationResolverManager : IServiceObject
    {
        public NcmResult OpenLocationResolver(StorageId storageId, out ILocationResolver resolver);
    }
}
