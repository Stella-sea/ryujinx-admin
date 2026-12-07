using Ryujinx.Horizon.Sdk.Ldn;
using Ryujinx.Horizon.Sdk.Ldn.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Ldn.Ldn.Ipc
{
    partial class UserServiceCreator : IUserServiceCreator
    {
        [CmifCommand(0)]
        // CreateUserLocalCommunicationService() -> object<nn::ldn::detail::IUserLocalCommunicationService>
        public LdnResult CreateUserLocalCommunicationService(out IUserLocalCommunicationService userLocalCommunicationService)
        {
            userLocalCommunicationService = new UserLocalCommunicationService();

            return LdnResult.Success;
        }

        [CmifCommand(1)] // 18.0.0+
        // CreateClientProcessMonitor() -> object<nn::ldn::detail::IClientProcessMonitor>
        public LdnResult CreateClientProcessMonitor(out IClientProcessMonitor clientProcessMonitor)
        {
            clientProcessMonitor = new ClientProcessMonitor();

            return LdnResult.Success;
        }
    }
}
