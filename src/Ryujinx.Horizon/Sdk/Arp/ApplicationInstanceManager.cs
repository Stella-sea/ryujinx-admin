using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using System;

namespace Ryujinx.Horizon.Sdk.Arp
{
    class ApplicationInstanceManager : IDisposable
    {
        public SystemEventType SystemEvent;
        public int EventHandle => Os.GetReadableHandleOfSystemEvent(ref SystemEvent);

        public readonly ApplicationInstance[] Entries = new ApplicationInstance[2];

        public ApplicationInstanceManager()
        {
            Os.CreateSystemEvent(out SystemEvent, EventClearMode.ManualClear, true).AbortOnFailure();
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Os.DestroySystemEvent(ref SystemEvent);
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
