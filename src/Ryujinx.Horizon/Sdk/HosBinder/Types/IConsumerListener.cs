namespace Ryujinx.Horizon.Sdk.HosBinder.Types
{
    interface IConsumerListener
    {
        void OnFrameAvailable(ref BufferItem item);
        void OnFrameReplaced(ref BufferItem item);
        void OnBuffersReleased();
    }
}
