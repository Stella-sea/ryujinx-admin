using LibHac.Common;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class DeviceOperator : IDeviceOperator, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IDeviceOperator> _baseOperator;

        public DeviceOperator(ref SharedRef<LibHac.FsSrv.Sf.IDeviceOperator> baseOperator)
        {
            _baseOperator = SharedRef<LibHac.FsSrv.Sf.IDeviceOperator>.CreateMove(ref baseOperator);
        }

        [CmifCommand(0)]
        // IsSdCardInserted() -> b8 is_inserted
        public FsResult IsSdCardInserted(out bool isInserted)
        {
            FsResult result = (FsResult)_baseOperator.Get.IsSdCardInserted(out isInserted).Value;

            return result;
        }

        [CmifCommand(200)]
        // IsGameCardInserted() -> b8 is_inserted
        public FsResult IsGameCardInserted(out bool isInserted)
        {
            FsResult result = (FsResult)_baseOperator.Get.IsGameCardInserted(out isInserted).Value;

            return result;
        }

        [CmifCommand(202)]
        // GetGameCardHandle() -> u32 gamecard_handle
        public FsResult GetGameCardHandle(out uint handle)
        {
            FsResult result = (FsResult)_baseOperator.Get.GetGameCardHandle(out handle).Value;

            return result;
        }

        public void Dispose()
        {
            _baseOperator.Destroy();
        }
    }
}
