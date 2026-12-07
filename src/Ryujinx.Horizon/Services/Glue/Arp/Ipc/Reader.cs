using LibHac;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Detail;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using ApplicationId = LibHac.ApplicationId;

namespace Ryujinx.Horizon.Services.Glue.Arp.Ipc
{
    partial class Reader : IServiceObject, IReader, LibHac.Arp.Impl.IReader
    {
        private readonly ApplicationInstanceManager _applicationInstanceManager;

        public Reader(ApplicationInstanceManager applicationInstanceManager)
        {
            _applicationInstanceManager = applicationInstanceManager;
        }
        
        public Result GetApplicationLaunchProperty(out LibHac.Arp.ApplicationLaunchProperty launchProperty, ulong processId)
        {
            GetApplicationInstanceId(out ulong applicationInstanceId, processId);
            
            Result result = new((uint)GetApplicationLaunchProperty(out ApplicationLaunchProperty internalLaunchProperty, applicationInstanceId));

            launchProperty = internalLaunchProperty;
            
            return result;
        }
        
        public Result GetApplicationLaunchPropertyWithApplicationId(out LibHac.Arp.ApplicationLaunchProperty launchProperty, ApplicationId applicationId)
        {
            Result result = new((uint)GetApplicationLaunchProperty(out ApplicationLaunchProperty internalLaunchProperty, applicationId.Value));

            launchProperty = internalLaunchProperty;
            
            return result;
        }

        [CmifCommand(0)]
        public ArpResult GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, ulong applicationInstanceId)
        {
            if (_applicationInstanceManager.Entries[applicationInstanceId] == null || !_applicationInstanceManager.Entries[applicationInstanceId].LaunchProperty.HasValue)
            {
                applicationLaunchProperty = default;

                return ArpResult.InvalidInstanceId;
            }

            applicationLaunchProperty = _applicationInstanceManager.Entries[applicationInstanceId].LaunchProperty.Value;

            return ArpResult.Success;
        }
        
        public Result GetApplicationControlProperty(out LibHac.Ns.ApplicationControlProperty controlProperty, ulong processId)
        {
            GetApplicationInstanceId(out ulong applicationInstanceId, processId);
            
            Result result = new((uint)GetApplicationControlProperty(out ApplicationControlProperty internalControlProperty, applicationInstanceId));

            controlProperty = internalControlProperty;
            
            return result;
        }
        
        public Result GetApplicationControlPropertyWithApplicationId(out LibHac.Ns.ApplicationControlProperty controlProperty, ApplicationId applicationId)
        {
            Result result = new((uint)GetApplicationControlProperty(out ApplicationControlProperty internalControlProperty, applicationId.Value));

            controlProperty = internalControlProperty;
            
            return result;
        }

        [CmifCommand(1)]
        public ArpResult GetApplicationControlProperty([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias, 0x4000)] out ApplicationControlProperty applicationControlProperty, ulong applicationInstanceId)
        {
            if (_applicationInstanceManager.Entries[applicationInstanceId] == null || !_applicationInstanceManager.Entries[applicationInstanceId].ControlProperty.HasValue)
            {
                applicationControlProperty = default;

                return ArpResult.InvalidInstanceId;
            }

            applicationControlProperty = _applicationInstanceManager.Entries[applicationInstanceId].ControlProperty.Value;

            return ArpResult.Success;
        }

        [CmifCommand(2)]
        public ArpResult GetApplicationProcessProperty(out ApplicationProcessProperty applicationProcessProperty, ulong applicationInstanceId)
        {
            if (_applicationInstanceManager.Entries[applicationInstanceId] == null || !_applicationInstanceManager.Entries[applicationInstanceId].ProcessProperty.HasValue)
            {
                applicationProcessProperty = default;

                return ArpResult.InvalidInstanceId;
            }

            applicationProcessProperty = _applicationInstanceManager.Entries[applicationInstanceId].ProcessProperty.Value;

            return ArpResult.Success;
        }

        [CmifCommand(3)]
        public ArpResult GetApplicationInstanceId(out ulong applicationInstanceId, ulong pid)
        {
            applicationInstanceId = 0;

            if (pid == 0)
            {
                return ArpResult.InvalidPid;
            }

            for (int i = 0; i < _applicationInstanceManager.Entries.Length; i++)
            {
                if (_applicationInstanceManager.Entries[i] != null && _applicationInstanceManager.Entries[i].Pid == pid)
                {
                    applicationInstanceId = (ulong)i;

                    return ArpResult.Success;
                }
            }

            return ArpResult.InvalidPid;
        }

        [CmifCommand(4)]
        public ArpResult GetApplicationInstanceUnregistrationNotifier(out IUnregistrationNotifier unregistrationNotifier)
        {
            unregistrationNotifier = new UnregistrationNotifier(_applicationInstanceManager);

            return ArpResult.Success;
        }

        [CmifCommand(5)]
        public ArpResult ListApplicationInstanceId(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ulong> applicationInstanceIdList)
        {
            count = 0;

            if (_applicationInstanceManager.Entries[0] != null)
            {
                applicationInstanceIdList[count++] = 0;
            }

            if (_applicationInstanceManager.Entries[1] != null)
            {
                applicationInstanceIdList[count++] = 1;
            }

            return ArpResult.Success;
        }

        [CmifCommand(6)]
        public ArpResult GetMicroApplicationInstanceId(out ulong microApplicationInstanceId, [ClientProcessId] ulong pid)
        {
            return GetApplicationInstanceId(out microApplicationInstanceId, pid);
        }

        [CmifCommand(7)]
        public ArpResult GetApplicationCertificate([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x528)] out ApplicationCertificate applicationCertificate, ulong applicationInstanceId)
        {
            if (_applicationInstanceManager.Entries[applicationInstanceId] == null)
            {
                applicationCertificate = default;

                return ArpResult.InvalidInstanceId;
            }

            applicationCertificate = _applicationInstanceManager.Entries[applicationInstanceId].Certificate.Value;

            return ArpResult.Success;
        }

        public void Dispose() {}
    }
}
