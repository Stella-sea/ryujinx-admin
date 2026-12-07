using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Capsrv;
using Ryujinx.Horizon.Sdk.Capsrv.Types;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using SkiaSharp;
using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace Ryujinx.Horizon.Services.Capture
{
    public class CaptureManager
    {
        private readonly string _sdCardPath = VirtualFileSystem.GetSdCardPath();

        private uint _shimLibraryVersion;

        private const int ScreenshotWidth = 1280;
        private const int ScreenshotHeight = 720;
        private const int ScreenshotBytesPerPixel = 4;
        private const int ScreenshotDataSize = ScreenshotWidth * ScreenshotHeight * ScreenshotBytesPerPixel; // 0x384000

        public CapsResult SetShimLibraryVersion(ulong pid, ulong shimLibraryVersion, AppletResourceUserId appletResourceUserId)
        {
            // TODO: Service checks if the pid is present in an internal list and returns ResultCode.BlacklistedPid if it is.
            //       The list contents needs to be determined.

            CapsResult resultCode = CapsResult.OutOfRange;

            if (shimLibraryVersion != 0)
            {
                if (_shimLibraryVersion == shimLibraryVersion)
                {
                    resultCode = CapsResult.Success;
                }
                else if (_shimLibraryVersion != 0)
                {
                    resultCode = CapsResult.ShimLibraryVersionAlreadySet;
                }
                else if (shimLibraryVersion == 1)
                {
                    resultCode = CapsResult.Success;

                    _shimLibraryVersion = 1;
                }
            }

            return resultCode;
        }

        public CapsResult SaveScreenShot(
            Span<byte> screenshotData,
            AppletResourceUserId appletResourceUserId,
            ulong titleId,
            out ApplicationAlbumEntry applicationAlbumEntry)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceCaps, new
            {
                appletResourceUserId,
                titleId,
                screenshotDataLength = screenshotData.Length,
            });

            applicationAlbumEntry = default;

            if (screenshotData.Length == 0)
            {
                return CapsResult.NullInputBuffer;
            }

            if (screenshotData.Length < ScreenshotDataSize)
            {
                Logger.Warning?.PrintMsg(
                    LogClass.ServiceCaps,
                    $"Invalid screenshot buffer size 0x{screenshotData.Length:X}; expected at least 0x{ScreenshotDataSize:X}.");

                return CapsResult.NullInputBuffer;
            }

            DateTime currentDateTime = DateTime.Now;

            applicationAlbumEntry = new ApplicationAlbumEntry()
            {
                Size = (ulong)Unsafe.SizeOf<ApplicationAlbumEntry>(),
                AES256 = titleId, // TODO: this is wrong
                AlbumFileDateTime = new AlbumFileDateTime()
                {
                    Year = (ushort)currentDateTime.Year,
                    Month = (byte)currentDateTime.Month,
                    Day = (byte)currentDateTime.Day,
                    Hour = (byte)currentDateTime.Hour,
                    Minute = (byte)currentDateTime.Minute,
                    Second = (byte)currentDateTime.Second,
                    UniqueId = 0,
                },
                AlbumStorage = AlbumStorage.Sd,
                AlbumFileContents = AlbumFileContents.Screenshot,
                Padding = new Array5<byte>(),
                Unknown0x1f = 1,
            };

            // NOTE: The hex hash is a HMAC-SHA256 (first 32 bytes) using a hardcoded secret key over the titleId, we can simulate it by hashing the titleId instead.
            string hash = Convert.ToHexString(SHA256.HashData(BitConverter.GetBytes(titleId)))[..0x20];

            string folderPath = Path.Combine(
                _sdCardPath,
                "Nintendo",
                "Album",
                currentDateTime.Year.ToString("0000", CultureInfo.InvariantCulture),
                currentDateTime.Month.ToString("00", CultureInfo.InvariantCulture),
                currentDateTime.Day.ToString("00", CultureInfo.InvariantCulture));

            string filePath = GenerateFilePath(folderPath, applicationAlbumEntry, currentDateTime, hash);

            _ = Directory.CreateDirectory(folderPath);

            while (File.Exists(filePath))
            {
                applicationAlbumEntry.AlbumFileDateTime.UniqueId++;
                filePath = GenerateFilePath(folderPath, applicationAlbumEntry, currentDateTime, hash);
            }

            using SKBitmap bitmap = new(new SKImageInfo(ScreenshotWidth, ScreenshotHeight, SKColorType.Rgba8888));

            Span<byte> pixels = bitmap.GetPixelSpan();

            if (pixels.Length == 0)
            {
                return CapsResult.InvalidArgument;
            }

            if (screenshotData.Length > ScreenshotDataSize)
            {
                screenshotData = screenshotData.Slice(0, ScreenshotDataSize);
            }
            
            screenshotData.CopyTo(pixels);

            using SKData data = bitmap.Encode(SKEncodedImageFormat.Jpeg, 80);
            using FileStream file = File.OpenWrite(filePath);
            data.SaveTo(file);

            return CapsResult.Success;
        }

        private string GenerateFilePath(string folderPath, ApplicationAlbumEntry applicationAlbumEntry, DateTime currentDateTime, string hash)
        {
            string fileName = $"{currentDateTime:yyyyMMddHHmmss}{applicationAlbumEntry.AlbumFileDateTime.UniqueId:00}-{hash}.jpg";

            return Path.Combine(folderPath, fileName);
        }
    }
}
