using Ryujinx.Horizon.Sdk.Nifm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Nifm.Detail
{
    interface IRequest : IServiceObject
    {
        public NifmResult GetRequestState(out RequestState requestState);
        public NifmResult GetResult();
        public NifmResult GetSystemEventReadableHandles(out int requestStateChangedEventHandle, out int event1Handle);
        public NifmResult Cancel();
        public NifmResult Submit();
        public NifmResult SetConnectionConfirmationOption(byte option);
        public NifmResult GetAppletInfo(
            uint themeColor,
            out uint appletId,
            out uint libraryAppletMode,
            out uint size,
            Span<byte> buffer);
    }
}
