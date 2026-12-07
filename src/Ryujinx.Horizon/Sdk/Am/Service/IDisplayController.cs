using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IDisplayController : IServiceObject
    {
        public AmResult TakeScreenShotOfOwnLayer(bool unknown1, int unknown2);
        public AmResult ReleaseLastApplicationCaptureBuffer();
        public AmResult ReleaseCallerAppletCaptureBuffer();
        public AmResult AcquireLastApplicationCaptureBufferEx(out bool acquired, out int transferMemoryHandle);
        public AmResult AcquireCallerAppletCaptureBufferEx(out bool acquired, out int transferMemoryHandle);
    }
}
