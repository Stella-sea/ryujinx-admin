using Ryujinx.Horizon.Sdk.HosBinder.Types;
using System.Collections.Generic;
using System.Threading;

namespace Ryujinx.Horizon.Services.NvnFlinger
{
    public static class HOSBinderManager
    {
        private static readonly Dictionary<int, IBinder> _registeredBinderObjects = new();

        private static int _lastBinderId = 0;

        private static readonly Lock _lock = new();

        public static int RegisterBinderObject(IBinder binder)
        {
            lock (_lock)
            {
                _lastBinderId++;

                _registeredBinderObjects.Add(_lastBinderId, binder);

                return _lastBinderId;
            }
        }

        internal static void UnregisterBinderObject(int binderId)
        {
            lock (_lock)
            {
                _registeredBinderObjects.Remove(binderId);
            }
        }

        internal static int GetBinderId(IBinder binder)
        {
            lock (_lock)
            {
                foreach (KeyValuePair<int, IBinder> pair in _registeredBinderObjects)
                {
                    if (ReferenceEquals(binder, pair.Value))
                    {
                        return pair.Key;
                    }
                }

                return -1;
            }
        }

        public static IBinder GetBinderObjectById(int binderId)
        {
            lock (_lock)
            {
                if (_registeredBinderObjects.TryGetValue(binderId, out IBinder binder))
                {
                    return binder;
                }

                return null;
            }
        }
    }
}
