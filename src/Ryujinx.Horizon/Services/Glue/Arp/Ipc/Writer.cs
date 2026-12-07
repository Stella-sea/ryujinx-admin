using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Detail;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Glue.Arp.Ipc
{
    partial class Writer : IWriter, IServiceObject
    {
        private readonly ApplicationInstanceManager _applicationInstanceManager;

        public Writer(ApplicationInstanceManager applicationInstanceManager)
        {
            _applicationInstanceManager = applicationInstanceManager;
        }

        [CmifCommand(0)]
        public ArpResult AcquireRegistrar(out IRegistrar registrar)
        {
            if (_applicationInstanceManager.Entries[0] != null)
            {
                if (_applicationInstanceManager.Entries[1] != null)
                {
                    registrar = null;

                    return ArpResult.NoFreeInstance;
                }
                else
                {
                    _applicationInstanceManager.Entries[1] = new ApplicationInstance();

                    registrar = new Registrar(_applicationInstanceManager.Entries[1]);
                }
            }
            else
            {
                _applicationInstanceManager.Entries[0] = new ApplicationInstance();

                registrar = new Registrar(_applicationInstanceManager.Entries[0]);
            }

            return ArpResult.Success;
        }

        [CmifCommand(1)]
        public ArpResult UnregisterApplicationInstance(ulong applicationInstanceId)
        {
            if (_applicationInstanceManager.Entries[applicationInstanceId] != null)
            {
                _applicationInstanceManager.Entries[applicationInstanceId] = null;
            }

            Os.SignalSystemEvent(ref _applicationInstanceManager.SystemEvent);

            return ArpResult.Success;
        }

        [CmifCommand(2)]
        public ArpResult AcquireApplicationProcessPropertyUpdater(out IUpdater updater, ulong applicationInstanceId)
        {
            updater = new Updater(_applicationInstanceManager, applicationInstanceId, false);

            return ArpResult.Success;
        }

        [CmifCommand(3)]
        public ArpResult AcquireApplicationCertificateUpdater(out IUpdater updater, ulong applicationInstanceId)
        {
            updater = new Updater(_applicationInstanceManager, applicationInstanceId, true);

            return ArpResult.Success;
        }
    }
}
