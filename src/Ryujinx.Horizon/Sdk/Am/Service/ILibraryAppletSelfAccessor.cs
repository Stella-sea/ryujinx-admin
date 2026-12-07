using Ryujinx.Audio;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ILibraryAppletSelfAccessor : IServiceObject
    {
        public AmResult PopInData(out IStorage storage);
        public AmResult PushOutData(IStorage storage);
        public ResultCode ExitProcessAndReturn();
        public ResultCode GetLibraryAppletInfo(out LibraryAppletInfo libraryAppletInfo);
        public ResultCode GetCallerAppletIdentityInfo(out AppletIdentifyInfo appletIdentifyInfo);
    }
}
