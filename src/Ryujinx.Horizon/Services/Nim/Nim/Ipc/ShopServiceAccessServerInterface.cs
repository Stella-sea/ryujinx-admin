using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Nim;
using Ryujinx.Horizon.Sdk.Nim.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.Nim.Nim.Ipc
{
    partial class ShopServiceAccessServerInterface : IShopServiceAccessServerInterface
    {
        [CmifCommand(0)]
        // CreateServerInterface(pid, handle<unknown>, u64) -> object<nn::ec::IShopServiceAccessServer>
        public NimResult CreateServerInterface([ClientProcessId] ulong pid, ulong pidPlaceholder, [CopyHandle] int transferMemoryHandle, out IShopServiceAccessServer service)
        {
            // Close transfer memory immediately as we don't use it.
            Syscall.CloseHandle(transferMemoryHandle);

            service = new ShopServiceAccessServer();

            Logger.Stub?.PrintStub(LogClass.ServiceNim);

            return NimResult.Success;
        }

        [CmifCommand(4)] // 10.0.0+
        // IsLargeResourceAvailable(pid) -> b8
        public NimResult IsLargeResourceAvailable([ClientProcessId] ulong pid, out bool isLargeResourceAvailable)
        {
            isLargeResourceAvailable = false;
            
            // TODO: Service calls arp:r GetApplicationInstanceId (10.0.0+) then if it fails it calls arp:r GetMicroApplicationInstanceId (10.0.0+)
            //       then if it fails it returns the arp:r result code.
            

            ApplicationLaunchProperty applicationLaunchProperty = default;
            using ArpApi arp = new();
            
            Result result = arp.GetApplicationInstanceId(out ulong applicationInstanceId, pid);

            if (result == Result.Success)
            {
                result = arp.GetApplicationLaunchProperty(out applicationLaunchProperty, applicationInstanceId);
            }

            if (result != Result.Success)
            {
                return (NimResult)result;
            }
            
            StorageId baseStorageId = applicationLaunchProperty.Storage;
            
            // NOTE: Service returns NimResult.InvalidArgument if baseStorageId is null, doesn't occur in our case.

            isLargeResourceAvailable = baseStorageId == StorageId.Host;

            return NimResult.Success;
        }

        [CmifCommand(5)] // 17.0.0+
        // CreateServerInterface2(pid, handle<unknown>, u64) -> object<nn::ec::IshopServiceAccessServer>
        public NimResult CreateServerInterface2([ClientProcessId] ulong pid, ulong pidPlaceholder, [CopyHandle] int transferMemoryHandle, out IShopServiceAccessServer service)
        {
            return CreateServerInterface(pid, pidPlaceholder, transferMemoryHandle, out service);
        }
    }
}
