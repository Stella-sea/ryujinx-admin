using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IHomeMenuFunctions : IServiceObject
    {
        public AmResult RequestToGetForeground();
        public AmResult GetPopFromGeneralChannelEvent(out int eventHandle);
    }
}
