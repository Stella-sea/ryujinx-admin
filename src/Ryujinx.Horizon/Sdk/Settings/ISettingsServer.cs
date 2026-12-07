using Ryujinx.Horizon.Sdk.Settings.System;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Settings
{
    interface ISettingsServer : IServiceObject
    {
        public SettingsResult GetLanguageCode(out LanguageCode languageCode);
        public SettingsResult GetAvailableLanguageCodes(Span<LanguageCode> codes, out uint count);
        public SettingsResult MakeLanguageCode(Language language, out LanguageCode code);
        public SettingsResult GetAvailableLanguageCodeCount(out uint count);
        public SettingsResult GetRegionCode(out RegionCode regionCode);
        public SettingsResult GetAvailableLanguageCodes2(Span<LanguageCode> codes, out uint count);
        public SettingsResult GetAvailableLanguageCodeCount2(out uint count);
        public SettingsResult GetKeyCodeMap(out KeyCodeMap map);
        public SettingsResult GetQuestFlag(out bool flag);
        public SettingsResult GetKeyCodeMap2(out KeyCodeMap map);
        public SettingsResult GetDeviceNickName(out DeviceNickName name);
    }
}
