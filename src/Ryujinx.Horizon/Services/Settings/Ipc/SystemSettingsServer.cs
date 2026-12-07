using LibHac;
using LibHac.Common;
using LibHac.Fs;
using LibHac.Fs.Fsa;
using LibHac.FsSystem;
using LibHac.Tools.FsSystem.NcaUtils;
using Ryujinx.Common.Logging;
using Ryujinx.Common.Utilities;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Fssrv.Impl;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Settings.System;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Services.Ncm;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Services.Settings.Ipc
{
    partial class SystemSettingsServer : ISystemSettingsServer
    {
        [CmifCommand(3)]
        // GetFirmwareVersion() -> buffer<nn::settings::system::FirmwareVersion, 0x1a, 0x100>
        public SettingsResult GetFirmwareVersion([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x100)] out FirmwareVersion firmwareVersion)
        {
            return GetFirmwareVersion2(out firmwareVersion);
        }

        [CmifCommand(4)]
        // GetFirmwareVersion2() -> buffer<nn::settings::system::FirmwareVersion, 0x1a, 0x100>
        public SettingsResult GetFirmwareVersion2([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x100)] out FirmwareVersion firmwareVersion)
        {
            byte[] firmwareData = GetFirmwareData();

            if (firmwareData != null)
            {
                firmwareVersion = MemoryMarshal.Read<FirmwareVersion>(firmwareData);

                return SettingsResult.Success;
            }

            const byte MajorFwVersion = 0x03;
            const byte MinorFwVersion = 0x00;
            const byte MicroFwVersion = 0x00;
            const byte Unknown = 0x00; //Build?

            const int RevisionNumber = 0x0A;

            const string Platform = "NX";
            const string UnknownHex = "7fbde2b0bba4d14107bf836e4643043d9f6c8e47";
            const string Version = "3.0.0";
            const string Build = "NintendoSDK Firmware for NX 3.0.0-10.0";

            // http://switchbrew.org/index.php?title=System_Version_Title
            using MemoryStream ms = new(0x100);

            BinaryWriter writer = new(ms);

            writer.Write(MajorFwVersion);
            writer.Write(MinorFwVersion);
            writer.Write(MicroFwVersion);
            writer.Write(Unknown);

            writer.Write(RevisionNumber);

            writer.Write(Encoding.ASCII.GetBytes(Platform));

            ms.Seek(0x28, SeekOrigin.Begin);

            writer.Write(Encoding.ASCII.GetBytes(UnknownHex));

            ms.Seek(0x68, SeekOrigin.Begin);

            writer.Write(Encoding.ASCII.GetBytes(Version));

            ms.Seek(0x80, SeekOrigin.Begin);

            writer.Write(Encoding.ASCII.GetBytes(Build));

            firmwareVersion = MemoryMarshal.Read<FirmwareVersion>(ms.ToArray());

            return SettingsResult.Success;
        }

        [CmifCommand(23)]
        // GetColorSetId() -> i32
        public SettingsResult GetColorSetId(out int id)
        {
            id = (int)Device.Current.System.State.ThemeColor;

            return SettingsResult.Success;
        }

        [CmifCommand(24)]
        // GetColorSetId() -> i32
        public SettingsResult SetColorSetId(int id)
        {
            Device.Current.System.State.ThemeColor = (ColorSet)id;

            return SettingsResult.Success;
        }

        [CmifCommand(37)]
        // GetSettingsItemValueSize(buffer<nn::settings::SettingsName, 0x19>, buffer<nn::settings::SettingsItemKey, 0x19>) -> u64
        public SettingsResult GetSettingsItemValueSize(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x48)] in SettingsName name,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x48)] in SettingsItemKey key,
            out ulong size)
        {
            size = 0;
            
            string askedSetting = Encoding.ASCII.GetString(name.Data).Trim('\0') + "!" + Encoding.ASCII.GetString(key.Data).Trim('\0');

            NxSettings.Settings.TryGetValue(askedSetting, out object nxSetting);

            if (nxSetting != null)
            {
                if (nxSetting is string stringValue)
                {
                    size = (ulong)stringValue.Length + 1;
                }
                else if (nxSetting is int)
                {
                    size = sizeof(int);
                }
                else if (nxSetting is bool)
                {
                    size = 1;
                }
                else
                {
                    throw new NotImplementedException(nxSetting.GetType().Name);
                }
            }

            return SettingsResult.Success;
        }

        [CmifCommand(38)]
        // GetSettingsItemValue(buffer<nn::settings::SettingsName, 0x19, 0x48>, buffer<nn::settings::SettingsItemKey, 0x19, 0x48>) -> (u64, buffer<unknown, 6, 0>)
        public SettingsResult GetSettingsItemValue(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x48)] in SettingsName name,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer | HipcBufferFlags.FixedSize, 0x48)] in SettingsItemKey key,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> data,
            out ulong size)
        {
            size = 0;
            
            string askedSetting = Encoding.ASCII.GetString(name.Data).Trim('\0') + "!" + Encoding.ASCII.GetString(key.Data).Trim('\0');

            NxSettings.Settings.TryGetValue(askedSetting, out object nxSetting);

            if (nxSetting != null)
            {
                if (nxSetting is string stringValue)
                {
                    if ((stringValue.Length + 1) > data.Length)
                    {
                        Logger.Error?.Print(LogClass.ServiceSet, $"{askedSetting} String value size is too big!");
                    }
                    else
                    {
                        Span<byte> span = Encoding.ASCII.GetBytes(stringValue + "\0").AsSpan();
                        span.CopyTo(data);
                        size = (ulong)span.Length;
                    }
                }

                if (nxSetting is int intValue)
                {
                    BitConverter.GetBytes(intValue).AsSpan().CopyTo(data);
                    size = 4;
                }
                else if (nxSetting is bool boolValue)
                {
                    data[0] = boolValue ? (byte)1 : (byte)0;
                    size = 1;
                }
                else
                {
                    throw new NotImplementedException(nxSetting.GetType().Name);
                }

                Logger.Debug?.Print(LogClass.ServiceSet, $"{askedSetting} set value: {nxSetting} as {nxSetting.GetType()}");
            }
            else
            {
                Logger.Error?.Print(LogClass.ServiceSet, $"{askedSetting} not found!");
            }

            return SettingsResult.Success;
        }

        [CmifCommand(60)]
        // IsUserSystemClockAutomaticCorrectionEnabled() -> bool
        public SettingsResult IsUserSystemClockAutomaticCorrectionEnabled(out bool enabled)
        {
            // NOTE: When set to true, is automatically synced with the internet.
            enabled = true;

            Logger.Stub?.PrintStub(LogClass.ServiceSet);

            return SettingsResult.Success;
        }

        [CmifCommand(62)]
        // GetDebugModeFlag() -> bool
        public SettingsResult GetDebugModeFlag(out bool flag)
        {
            flag = false;

            Logger.Stub?.PrintStub(LogClass.ServiceSet);

            return SettingsResult.Success;
        }

        [CmifCommand(68)]
        // GetSerialNumber() -> buffer<nn::settings::system::SerialNumber, 0x16>
        public SettingsResult GetSerialNumber([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x18)] out SerialNumber serialNumber)
        {
            serialNumber = MemoryMarshal.Read<SerialNumber>(Encoding.ASCII.GetBytes("RYU00000000000"));

            return SettingsResult.Success;
        }

        [CmifCommand(77)]
        // GetDeviceNickName() -> buffer<nn::settings::system::DeviceNickName, 0x16>
        public SettingsResult GetDeviceNickName([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x80)] out DeviceNickName name)
        {
            name = default;
            
            Device.Current.System.State.DeviceNickName.Data.CopyTo(name.Data);

            return SettingsResult.Success;
        }

        [CmifCommand(78)]
        // SetDeviceNickName(buffer<nn::settings::system::DeviceNickName, 0x15>)
        public SettingsResult SetDeviceNickName([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x80)] in DeviceNickName name)
        {
            name.Data.CopyTo(Device.Current.System.State.DeviceNickName.Data);

            return SettingsResult.Success;
        }

        [CmifCommand(90)]
        // GetMiiAuthorId() -> nn::util::Uuid
        public SettingsResult GetMiiAuthorId(out UInt128 uuid)
        {
            // NOTE: If miiAuthorId is null SettingsResult.NullMiiAuthorIdBuffer is returned.
            //       Doesn't occur in our case.

            uuid = UInt128Utils.FromHex("5279754d69694e780000000000000000"); // RyuMiiNx

            return SettingsResult.Success;
        }

        private byte[] GetFirmwareData()
        {
            const ulong SystemVersionTitleId = 0x0100000000000809;

            string contentPath = NcmService.ContentManager.GetInstalledContentPath(SystemVersionTitleId, StorageId.BuiltInSystem, NcaContentType.Data);

            if (string.IsNullOrWhiteSpace(contentPath))
            {
                return null;
            }

            string firmwareTitlePath = VirtualFileSystem.SwitchPathToSystemPath(contentPath);

            using IStorage firmwareStorage = new LocalStorage(firmwareTitlePath, FileAccess.Read);
            Nca firmwareContent = new(Device.Current.FileSystem.KeySet, firmwareStorage);

            if (!firmwareContent.CanOpenSection(NcaSectionType.Data))
            {
                return null;
            }

            IFileSystem firmwareRomFs = firmwareContent.OpenFileSystem(NcaSectionType.Data, Device.Current.Config.FsIntegrityCheckLevel);

            using UniqueRef<IFile> firmwareFile = new();

            Result result = firmwareRomFs.OpenFile(ref firmwareFile.Ref, "/file".ToU8Span(), OpenMode.Read);
            if (result.IsFailure())
            {
                return null;
            }

            result = firmwareFile.Get.GetSize(out long fileSize);
            if (result.IsFailure())
            {
                return null;
            }

            byte[] data = new byte[fileSize];

            result = firmwareFile.Get.Read(out _, 0, data);
            if (result.IsFailure())
            {
                return null;
            }

            return data;
        }
    }
}
