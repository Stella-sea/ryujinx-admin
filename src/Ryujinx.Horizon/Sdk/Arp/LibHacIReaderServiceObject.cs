using LibHac;
using LibHac.Common;
using System;

namespace Ryujinx.Horizon.Sdk.Arp
{
    internal class LibHacIReaderServiceObject : LibHac.Sm.IServiceObject
    {
        private SharedRef<LibHac.Arp.Impl.IReader> _serviceObject;

        public LibHacIReaderServiceObject(ref SharedRef<LibHac.Arp.Impl.IReader> serviceObject)
        {
            _serviceObject = SharedRef<LibHac.Arp.Impl.IReader>.CreateCopy(in serviceObject);
        }

        public void Dispose()
        {
            _serviceObject.Destroy();
        }

        public Result GetServiceObject(ref SharedRef<IDisposable> serviceObject)
        {
            serviceObject.SetByCopy(in _serviceObject);

            return Result.Success;
        }
    }
}
