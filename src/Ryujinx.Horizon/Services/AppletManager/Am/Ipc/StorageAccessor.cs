using Ryujinx.Audio;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Am.Service;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.AppletManager.Am.Ipc
{
    partial class StorageAccessor : IStorageAccessor
    {
        private readonly IStorage _storage;

        public StorageAccessor(IStorage storage)
        {
            _storage = storage;
        }

        [CmifCommand(0)]
        // GetSize() -> u64
        public ResultCode GetSize(out ulong size)
        {
            size = (ulong)_storage.Data.Length;

            return ResultCode.Success;
        }

        [CmifCommand(10)]
        // Write(u64, buffer<bytes, 0x21>)
        public AmResult Write(
            ulong writePosition,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> buffer)
        {
            if (_storage.IsReadOnly)
            {
                return AmResult.ObjectInvalid;
            }

            if (writePosition > (ulong)_storage.Data.Length)
            {
                return AmResult.OutOfBounds;
            }

            int size = Math.Min(buffer.Length, _storage.Data.Length - (int)writePosition);

            if (size > 0)
            {
                buffer[..size].CopyTo(_storage.Data.AsSpan((int)writePosition));
            }

            return AmResult.Success;
        }

        [CmifCommand(11)]
        // Read(u64) -> buffer<bytes, 0x22>
        public AmResult Read(
            ulong readPosition,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> buffer)
        {
            if (readPosition > (ulong)_storage.Data.Length)
            {
                return AmResult.OutOfBounds;
            }

            int size = Math.Min(buffer.Length, _storage.Data.Length - (int)readPosition);

            _storage.Data.AsSpan((int)readPosition, size).CopyTo(buffer);

            return AmResult.Success;
        }
    }
}
