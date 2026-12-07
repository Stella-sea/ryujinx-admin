using Ryujinx.Horizon.Results;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Ryujinx.Horizon.Kernel.Common
{
    public abstract class KAutoObject
    {
        private static ConcurrentDictionary<string, KAutoObject> AutoObjectNames = new ();
        
        private int _referenceCount = 1;

        public virtual Result SetName(string name)
        {
            if (!AutoObjectNames.TryAdd(name, this))
            {
                return KernelResult.InvalidState;
            }

            return Result.Success;
        }

        public static Result RemoveName(string name)
        {
            if (!AutoObjectNames.TryRemove(name, out _))
            {
                return KernelResult.NotFound;
            }

            return Result.Success;
        }

        public static KAutoObject FindNamedObject(string name)
        {
            return AutoObjectNames.GetValueOrDefault(name);
        }

        public void Open()
        {
            int newRefCount = Interlocked.Increment(ref _referenceCount);

            Debug.Assert(newRefCount >= 2);
        }

        public void Close()
        {
            int newRefCount = Interlocked.Decrement(ref _referenceCount);

            Debug.Assert(newRefCount >= 0);

            if (newRefCount == 0)
            {                
                Destroy();
            }
        }

        protected virtual void Destroy()
        {
        }
        
        // TODO: Remove when Horizon becomes persistent
        public static void Dispose()
        {
            AutoObjectNames.Clear();
        }
    }
}
