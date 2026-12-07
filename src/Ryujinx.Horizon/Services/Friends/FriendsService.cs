using Ryujinx.Horizon.Sdk.Sf.Hipc;

namespace Ryujinx.Horizon.Services.Friends
{
    sealed class FriendsService : ServiceBase, IService
    {
        public static int ServiceCount => 1;

        private static FriendsIpcServer _friendsServer;
        
        protected override void Run()
        {
            _friendsServer = IpcServer.Create<FriendsIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _friendsServer.Stop();
        }
    }
}
