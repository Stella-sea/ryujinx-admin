using System;
using System.Collections.Concurrent;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    public interface IAppletFifo<T> : IProducerConsumerCollection<T>
    {
        event EventHandler DataAvailable;
    }
}
