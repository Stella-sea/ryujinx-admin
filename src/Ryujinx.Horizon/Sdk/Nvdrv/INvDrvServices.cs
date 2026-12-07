using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Nvdrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Nvdrv
{
    interface INvDrvServices : IServiceObject
    {
        public NvResult Open(Span<byte> path, out int fd, out NvInnerResult error);
        public NvResult Ioctl(
            int fd,
            NvIoctl ioctlCommand,
            Span<byte> inArgs,
            out NvInnerResult error,
            Span<byte> outArgs);
        
        public NvResult Close(int fd, out NvInnerResult error);
        public NvResult Initialize(
            uint transferMemSize,
            int clientHandle,
            int transferMemHandle,
            out NvInnerResult error);
        
        public NvResult QueryEvent(int fd, uint eventId, out NvInnerResult error, out int eventHandle);
        public NvResult MapSharedMemory(int fd, uint argument, int sharedMemHandle, out NvInnerResult error);
        public NvResult GetStatus(out NvStatus nvStatus, out NvInnerResult error);
        public NvResult SetAruidWithoutCheck(AppletResourceUserId aruid, out NvInnerResult error);
        public NvResult SetAruid(AppletResourceUserId aruid, ulong pid, out NvInnerResult error);
        public NvResult DumpGraphicsMemoryInfo();
        public NvResult InitializeDevtools(uint size, int transferMemHandle, out NvInnerResult error);
        public NvResult Ioctl2(
            int fd,
            NvIoctl ioctlCommand,
            Span<byte> inArgs,
            Span<byte> buffer,
            out NvInnerResult error,
            Span<byte> outArgs);

        public NvResult Ioctl3(
            int fd,
            NvIoctl ioctlCommand,
            Span<byte> inArgs,
            out NvInnerResult error,
            Span<byte> outArgs,
            Span<byte> buffer);

        public NvResult SetGraphicsFirmwareMemoryMarginEnabled(ulong unknown);
    }
}
