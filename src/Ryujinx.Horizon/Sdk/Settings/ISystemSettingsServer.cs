using Ryujinx.Horizon.Sdk.Settings.System;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Settings
{
    interface ISystemSettingsServer : IServiceObject
    {
        public SettingsResult GetFirmwareVersion(out FirmwareVersion firmwareVersion);
        public SettingsResult GetFirmwareVersion2(out FirmwareVersion firmwareVersion);
        public SettingsResult GetColorSetId(out int id);
        public SettingsResult SetColorSetId(int id);
        public SettingsResult GetSettingsItemValueSize(in SettingsName name, in SettingsItemKey key, out ulong size);
        public SettingsResult GetSettingsItemValue(in SettingsName name, in SettingsItemKey key, Span<byte> data, out ulong size);
        public SettingsResult IsUserSystemClockAutomaticCorrectionEnabled(out bool enabled);
        public SettingsResult GetDebugModeFlag(out bool flag);
        public SettingsResult GetSerialNumber(out SerialNumber serialNumber);
        public SettingsResult GetDeviceNickName(out DeviceNickName name);
        public SettingsResult SetDeviceNickName(in DeviceNickName name);
        public SettingsResult GetMiiAuthorId(out UInt128 uuid);
    }
}
