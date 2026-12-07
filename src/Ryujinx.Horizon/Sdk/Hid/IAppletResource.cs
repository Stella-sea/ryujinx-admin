using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Hid
{
    interface IAppletResource : IServiceObject
    {
        public HidResult GetSharedMemoryHandle(out int handle);
    }
}
