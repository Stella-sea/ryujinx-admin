using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Aocsrv.Detail;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ec;
using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ncm;
using System;
using System.Collections.Generic;
using ApplicationId = Ryujinx.Horizon.Sdk.Ncm.Types.ApplicationId;

namespace Ryujinx.Horizon.Services.Ns.Aoc.Ipc
{
    partial class AddOnContentManager : IAddOnContentManager, IDisposable
    {
        private SystemEventType _addOnContentListChangedEvent;

        private ulong _addOnContentBaseId;

        private readonly List<ulong> _mountedAocTitleIds = [];

        public AddOnContentManager()
        {
            Os.CreateSystemEvent(out _addOnContentListChangedEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        [CmifCommand(2)]
        // CountAddOnContent(pid) -> u32
        public NsResult CountAddOnContent([ClientProcessId] ulong pid, out uint count)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            return CountAddOnContentImpl(pid, applicationLaunchProperty.ApplicationId, out count);
        }

        [CmifCommand(3)]
        // ListAddOnContent(u32 start_index, u32 buffer_size, pid) -> (u32 count, buffer<u32>)
        public NsResult ListAddOnContent(
            uint startIndex, 
            uint bufferSize, 
            [ClientProcessId] ulong pid, 
            out uint count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<uint> buffer)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            return ListAddContentImpl(pid, startIndex, bufferSize, applicationLaunchProperty.ApplicationId, buffer, out count);
        }

        [CmifCommand(5)]
        // GetAddOnContentBaseId(pid) -> u64
        public NsResult GetAddOnContentBaseId([ClientProcessId] ulong pid, out ulong baseId)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            return GetAddOnContentBaseIdImpl(pid, applicationLaunchProperty.ApplicationId, out baseId);
        }

        [CmifCommand(7)]
        // PrepareAddOnContent(u32 index, pid)
        public NsResult PrepareAddOnContent(uint index, [ClientProcessId] ulong pid)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            return PrepareAddOnContentImpl(pid, index,  applicationLaunchProperty.ApplicationId);
        }

        [CmifCommand(8)] // 4.0.0+
        // GetAddOnContentListChangedEvent() -> handle<copy>
        public NsResult GetAddOnContentListChangedEvent([CopyHandle] out int eventHandle)
        {
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _addOnContentListChangedEvent);
            
            return NsResult.Success;
        }

        [CmifCommand(9)] // 10.0.0+
        // GetAddOnContentLostErrorCode() -> u64
        public NsResult GetAddOnContentLostErrorCode(out ulong lostErrorCode)
        {
            // NOTE: 0x7D0A4 -> 2164-1000
            lostErrorCode = GetAddOnContentLostErrorCodeImpl(0x7D0A4);

            return NsResult.Success;
        }

        [CmifCommand(10)] // 11.0.0+
        // GetAddOnContentListChangedEventWithProcessId(pid) -> handle<copy>
        public NsResult GetAddOnContentListChangedEventWithProcessId([ClientProcessId] ulong pid, [CopyHandle] out int eventHandle)
        {
            eventHandle = 0;
            
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            // TODO: Found where stored value is used.
            NsResult resultCode = GetAddOnContentBaseIdFromTitleId(pid, applicationLaunchProperty.ApplicationId);

            if (resultCode != NsResult.Success)
            {
                return resultCode;
            }
            
            eventHandle = Os.GetReadableHandleOfSystemEvent(ref _addOnContentListChangedEvent);

            return NsResult.Success;
        }

        [CmifCommand(11)] // 13.0.0+
        // NotifyMountAddOnContent(pid, u64 title_id)
        public NsResult NotifyMountAddOnContent([ClientProcessId] ulong pid, ulong titleId)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            if (_mountedAocTitleIds.Count <= 0x7F)
            {
                _mountedAocTitleIds.Add(titleId);
            }

            return NsResult.Success;
        }

        [CmifCommand(12)] // 13.0.0+
        // NotifyUnmountAddOnContent(pid, u64 title_id)
        public NsResult NotifyUnmountAddOnContent([ClientProcessId] ulong pid, ulong titleId)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationLaunchProperty(out ApplicationLaunchProperty applicationLaunchProperty, applicationInstanceId);

            _mountedAocTitleIds.Remove(titleId);

            return NsResult.Success;
        }

        [CmifCommand(50)] // 13.0.0+
        // CheckAddOnContentMountStatus(pid)
        public NsResult CheckAddOnContentMountStatus([ClientProcessId] ulong pid)
        {
            // NOTE: Service call arp:r GetApplicationLaunchProperty to get TitleId using the PId.
            //       Then it does some internal checks and returns InvalidBufferSize if they fail.

            Logger.Stub?.PrintStub(LogClass.ServiceNs);

            return NsResult.Success;
        }

        [CmifCommand(100)] // 7.0.0+
        // CreateEcPurchasedEventManager() -> object<nn::ec::IPurchaseEventManager>
        public NsResult CreateEcPurchasedEventManager(out IPurchaseEventManager purchaseEventManager)
        {
            purchaseEventManager = new PurchaseEventManager();

            return NsResult.Success;
        }

        [CmifCommand(101)] // 9.0.0+
        // CreatePermanentEcPurchasedEventManager() -> object<nn::ec::IPurchaseEventManager>
        public NsResult CreatePermanentEcPurchasedEventManager(out IPurchaseEventManager purchaseEventManager)
        {
            // NOTE: Service call arp:r to get the TitleId, do some extra checks and pass it to returned interface.

            purchaseEventManager = new PurchaseEventManager();

            return NsResult.Success;
        }

        [CmifCommand(110)] // 12.0.0+
        // CreateContentsServiceManager() -> object<nn::ec::IContentsServiceManager>
        public NsResult CreateContentsServiceManager(out IContentsServiceManager contentsServiceManager)
        {
            contentsServiceManager = new ContentsServiceManager();

            return NsResult.Success;
        }

        private NsResult CountAddOnContentImpl(ulong pid, ApplicationId titleId, out uint count)
        {
            count = 0;
            // NOTE: Service call sys:set GetQuestFlag and store it internally.
            //       If QuestFlag is true, counts some extra titles.

            NsResult resultCode = GetAddOnContentBaseIdFromTitleId(pid, titleId);

            if (resultCode != NsResult.Success)
            {
                return resultCode;
            }

            // TODO: This should use _addOnContentBaseId;
            count = (uint)NcmService.ContentManager.GetAocCount();

            return NsResult.Success;
        }

        private NsResult ListAddContentImpl(ulong pid, uint startIndex, uint bufferSize, ApplicationId titleId, Span<uint> buffer, out uint count)
        {
            count = 0;
            // NOTE: Service call sys:set GetQuestFlag and store it internally.
            //       If QuestFlag is true, counts some extra titles.

            // TODO: This should use _addOnContentBaseId;
            uint aocTotalCount = (uint)NcmService.ContentManager.GetAocCount();

            if (bufferSize > buffer.Length)
            {
                return NsResult.InvalidBufferSize;
            }

            if (aocTotalCount <= startIndex)
            {
                return NsResult.Success;
            }

            IList<ulong> aocTitleIds = NcmService.ContentManager.GetAocTitleIds();

            GetAddOnContentBaseIdFromTitleId(pid, titleId);

            count = 0;

            for (int i = 0; i < bufferSize; i++)
            {
                if (i + (int)startIndex < aocTitleIds.Count)
                {
                    buffer[i] = (uint)(aocTitleIds[i + (int)startIndex] - _addOnContentBaseId);

                    count++;
                }
            }

            return NsResult.Success;
        }

        private NsResult GetAddOnContentBaseIdImpl(ulong pid, ApplicationId titleId, out ulong addOnContentBaseId)
        {
            NsResult resultCode = GetAddOnContentBaseIdFromTitleId(pid, titleId);

            addOnContentBaseId = _addOnContentBaseId;

            return resultCode;
        }

        private NsResult GetAddOnContentBaseIdFromTitleId(ulong pid, ApplicationId  titleId)
        {
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty nacp, applicationInstanceId);
            
            _addOnContentBaseId = nacp.AddOnContentBaseId;

            if (_addOnContentBaseId == 0)
            {
                _addOnContentBaseId = titleId.Id + 0x1000;
            }

            return NsResult.Success;
        }

        private NsResult PrepareAddOnContentImpl(ulong pid, uint index, ApplicationId titleId)
        {
            NsResult resultCode = GetAddOnContentBaseIdFromTitleId(pid, titleId);

            if (resultCode != NsResult.Success)
            {
                return resultCode;
            }

            // TODO: Service calls ns:am RegisterContentsExternalKey?, GetOwnedApplicationContentMetaStatus? etc...
            //       Ideally, this should probably initialize the AocData values for the specified index

            Logger.Stub?.PrintStub(LogClass.ServiceNs, new { index });

            return NsResult.Success;
        }

        private static ulong GetAddOnContentLostErrorCodeImpl(int errorCode)
        {
            return ((ulong)errorCode & 0x1FF | ((((ulong)errorCode >> 9) & 0x1FFF) << 32)) + 2000;
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref _addOnContentListChangedEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
