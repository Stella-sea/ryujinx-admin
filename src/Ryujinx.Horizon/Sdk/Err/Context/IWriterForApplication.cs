using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Err.Context
{
    interface IWriterForApplication : IServiceObject
    {
        public EctxResult CreateContextRegistrar(out IContextRegistrar contextRegistrar);
    }
}
