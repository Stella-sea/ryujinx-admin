using Ryujinx.Horizon.Sdk.Err;
using Ryujinx.Horizon.Sdk.Err.Context;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Glue.Ectx.Ipc
{
    partial class WriterForApplication : IWriterForApplication
    {
        [CmifCommand(0)]
        // CreateContextRegistrar() -> object<nn::err::context::IContextRegistrar>
        public EctxResult CreateContextRegistrar(out IContextRegistrar contextRegistrar)
        {
            contextRegistrar = new ContextRegistrar();

            return EctxResult.Success;
        }
    }
}
