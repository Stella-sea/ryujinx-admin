using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ldn.Detail
{
    interface IUserServiceCreator : IServiceObject
    {
        public LdnResult CreateUserLocalCommunicationService(out IUserLocalCommunicationService userLocalCommunicationService);
        public LdnResult CreateClientProcessMonitor(out IClientProcessMonitor clientProcessMonitor);
    }
}
