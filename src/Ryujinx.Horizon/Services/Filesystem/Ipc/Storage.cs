using LibHac.Common;
using Ryujinx.Common;
using Ryujinx.Common.Configuration;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Threading;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class Storage : IStorage, IDisposable
    {
        private SharedRef<LibHac.FsSrv.Sf.IStorage> _baseStorage;

        public Storage(ref SharedRef<LibHac.FsSrv.Sf.IStorage> baseStorage)
        {
            _baseStorage = SharedRef<LibHac.FsSrv.Sf.IStorage>.CreateMove(ref baseStorage);
        }

        private const string Xc2JpTitleId = "0100f3400332c000";
        private const string Xc2GlobalTitleId = "0100e95004038000";
        private static bool IsXc2 => TitleIDs.CurrentApplication.Value.OrDefault() is Xc2GlobalTitleId or Xc2JpTitleId;

        [CmifCommand(0)]
        // Read(u64 offset, u64 length) -> buffer<u8, 0x46, 0> buffer
        public FsResult Read(
            ulong offset, 
            ulong size, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> buffer)
        {
            // Use smaller length to avoid overflows.
            if (size > (ulong)buffer.Length)
            {
                size = (ulong)buffer.Length;
            }

            FsResult result;

            try
            {
                result = (FsResult)_baseStorage.Get.Read((long)offset, new LibHac.Sf.OutBuffer(buffer), (long)size).Value;
            }
            catch (HorizonResultException hre) when (hre.IsOfResultType(LibHac.Fs.ResultFs.NonRealDataVerificationFailed))
            {
                Logger.Error?.Print(LogClass.ServiceFs, 
                    $"Encountered corrupted data in filesystem storage @ offset 0x{offset:X8}, size 0x{size:X8}. " +
                    "Please redump the current game and/or update from your console.");
                result = (FsResult)LibHac.Fs.ResultFs.NonRealDataVerificationFailed.Value.Value;
            }

            if (Device.Current.Config.DirtyHacks.IsEnabled(DirtyHack.Xc2MenuSoftlockFix) && IsXc2)
            {
                // Add a load-bearing sleep to avoid XC2 softlock
                // https://web.archive.org/web/20240728045136/https://github.com/Ryujinx/Ryujinx/issues/2357
                Thread.Sleep(2);
            }

            return result;
        }

        [CmifCommand(4)]
        // GetSize() -> u64 size
        public FsResult GetSize(out long size)
        {
            return (FsResult)_baseStorage.Get.GetSize(out size).Value;
        }

        public void Dispose()
        {
            _baseStorage.Destroy();
        }
    }
}
