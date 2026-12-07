using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    interface IDeviceOperator : IServiceObject
    {
        public FsResult IsSdCardInserted(out bool isInserted);
        public FsResult IsGameCardInserted(out bool isInserted);
        public FsResult GetGameCardHandle(out uint handle);
    }
}
