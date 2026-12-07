using Ryujinx.Common.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    [StructLayout(LayoutKind.Sequential, Pack = 4, Size = Size)]
    public struct Ver3StoreData
    {
        public const int Size = 0x60;

        private Array96<byte> _storage;

        public Span<byte> Storage => _storage.AsSpan();

        // TODO: define all getters/setters
    }
}
