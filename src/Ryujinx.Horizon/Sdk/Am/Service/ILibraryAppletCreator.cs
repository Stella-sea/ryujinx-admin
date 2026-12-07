using Ryujinx.Audio;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ILibraryAppletCreator : IServiceObject
    {
        public ResultCode CreateLibraryApplet(
            AppletId appletId, 
            int libraryAppletMode, 
            out ILibraryAppletAccessor libraryAppletAccessor);
        
        public ResultCode CreateLibraryAppletEx(
            AppletId appletId, 
            int libraryAppletMode, 
            uint threadId,
            out ILibraryAppletAccessor libraryAppletAccessor);
        
        public AmResult CreateStorage(long size, out IStorage storage);
        public AmResult CreateTransferMemoryStorage(
            bool isReadOnly,
            long size,
            int handle,
            out IStorage storage);

        public AmResult CreateHandleStorage(long size, int handle, out IStorage storage);
    }
}
