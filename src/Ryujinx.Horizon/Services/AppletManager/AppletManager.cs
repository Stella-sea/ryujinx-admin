using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Sdk.Am.Types;
using System.Collections.Concurrent;

namespace Ryujinx.Horizon.Services.AppletManager
{
    public class AppletManager
    {
        internal KTransferMemory AppletCaptureBufferTransfer { get; private set; }
        
        public ConcurrentQueue<AppletMessage> Messages { get; }

        public FocusState FocusState { get; private set; }

        public KEvent MessageEvent { get; }

        public IdDictionary AppletResourceUserIds { get; }

        public IdDictionary IndirectLayerHandles { get; }

        public AppletManager(ulong pa)
        {
            KPageList appletCaptureBufferPageList = new();
            
            appletCaptureBufferPageList.AddRange(pa, AmService.AppletCaptureBufferSize / KPageTableBase.PageSize);
            
            SharedMemoryStorage appletCaptureBufferStorage = new(appletCaptureBufferPageList);

            AppletCaptureBufferTransfer = new KTransferMemory(appletCaptureBufferStorage);
            
            Messages = new ConcurrentQueue<AppletMessage>();
            MessageEvent = new KEvent();

            AppletResourceUserIds = new IdDictionary();
            IndirectLayerHandles = new IdDictionary();
        }
        
        public void ReturnFocus() => SetFocus(true);

        public void SetFocus(bool isFocused)
        {
            FocusState = isFocused ? FocusState.InFocus : FocusState.OutOfFocus;

            Messages.Enqueue(AppletMessage.FocusStateChanged);

            if (isFocused)
            {
                Messages.Enqueue(AppletMessage.ChangeIntoForeground);
            }

            MessageEvent.ReadableEvent.Signal();
        }
    }
}
