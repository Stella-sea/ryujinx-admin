using System;

namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    public interface IStoredData<T> : IElement, IEquatable<T> where T : notnull
    {
        byte Type { get; }

        CreateId CreateId { get; }

        MiiResult InvalidData { get; }

        bool IsValid();
    }
}
