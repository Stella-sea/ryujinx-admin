using Ryujinx.Horizon.Services.Sockets.Bsd;

namespace Ryujinx.Horizon.Sdk.Socket.Types
{
    class PollEvent
    {
        public PollEventData Data;
        public IFileDescriptor FileDescriptor { get; }

        public PollEvent(PollEventData data, IFileDescriptor fileDescriptor)
        {
            Data = data;
            FileDescriptor = fileDescriptor;
        }
    }
}
