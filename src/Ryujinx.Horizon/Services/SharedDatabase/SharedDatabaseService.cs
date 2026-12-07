using LibHac;
using Ryujinx.Horizon.Sdk.Mii;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.SharedDatabase.Avm;
using Ryujinx.Horizon.Services.SharedDatabase.Mii;
using Ryujinx.Horizon.Services.SharedDatabase.Pdm;
using Ryujinx.Horizon.Services.SharedDatabase.Pl;
using System;

namespace Ryujinx.Horizon.Services.SharedDatabase
{
    public sealed class SharedDatabaseService : ServiceBase, IService, IDisposable
    {
        public static int ServiceCount => 4;

        private static AvmIpcServer _avmServer;
        private static MiiIpcServer _miiServer;
        private static PdmIpcServer _pdmServer;
        private static PlIpcServer _plServer;
        
        public static DatabaseImpl Database;
        
        public static HorizonClient SdbClient { get; set; }
        
        protected override void Run()
        {
            Database = new DatabaseImpl();
            
            _avmServer = IpcServer.Create<AvmIpcServer>(this);
            _miiServer = IpcServer.Create<MiiIpcServer>(this);
            _pdmServer = IpcServer.Create<PdmIpcServer>(this);
            _plServer = IpcServer.Create<PlIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _avmServer.Stop();
            _miiServer.Stop();
            _pdmServer.Stop();
            _plServer.Stop();
        }

        public void Dispose()
        {
            Database = null;
        }
    }
}
