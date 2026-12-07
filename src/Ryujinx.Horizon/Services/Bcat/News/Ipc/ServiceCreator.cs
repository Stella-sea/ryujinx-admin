using Ryujinx.Horizon.Sdk.News.Detail.Ipc;
using Ryujinx.Horizon.Sdk.News.Types;

namespace Ryujinx.Horizon.Services.Bcat.News.Ipc
{
    partial class ServiceCreator : IServiceCreator
    {
        private NewsServicePermissionLevel _permissions;

        public ServiceCreator(NewsServicePermissionLevel permissions)
        {
            _permissions = permissions;
        }
    }
}
