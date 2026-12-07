using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Settings.System;
using Ryujinx.Horizon.Sdk.Settings.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Services.Settings.Ipc
{
    partial class SettingsServer : ISettingsServer
    {
        [CmifCommand(0)]
        // GetLanguageCode() -> nn::settings::LanguageCode
        public SettingsResult GetLanguageCode(out LanguageCode languageCode)
        {
            languageCode = Device.Current.System.State.DesiredLanguageCode;

            return SettingsResult.Success;
        }

        [CmifCommand(1)]
        // GetAvailableLanguageCodes() -> (u32, buffer<nn::settings::LanguageCode, 0xa>)
        public SettingsResult GetAvailableLanguageCodes([Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer)] Span<LanguageCode> codes, out uint count)
        {
            count = uint.Min((uint)codes.Length, 0xF);

            for (int index = 0; index < count; index++)
            {
                codes[index] = SystemStateMgr.GetLanguageCode(index);
            }

            return SettingsResult.Success;
        }

        [CmifCommand(2)] // 4.0.0+
        // MakeLanguageCode(nn::settings::Language language_index) -> nn::settings::LanguageCode
        public SettingsResult MakeLanguageCode(Language language, out LanguageCode code)
        {
            code = default;
            
            if ((uint)language >= (uint)SystemStateMgr.LanguageCodes.Length)
            {
                return SettingsResult.LanguageOutOfRange;
            }

            code = SystemStateMgr.GetLanguageCode((int)language);

            return SettingsResult.Success;
        }

        [CmifCommand(3)]
        // GetAvailableLanguageCodeCount() -> u32
        public SettingsResult GetAvailableLanguageCodeCount(out uint count)
        {
            count = uint.Min((uint)SystemStateMgr.LanguageCodes.Length, 0xF);

            return SettingsResult.Success;
        }

        [CmifCommand(4)]
        // GetRegionCode() -> u32 nn::settings::RegionCode
        public SettingsResult GetRegionCode(out RegionCode regionCode)
        {
            // NOTE: Service mount 0x8000000000000050 savedata and read the region code here.

            regionCode = (RegionCode)Device.Current.System.State.DesiredRegionCode;

            if (regionCode is < RegionCode.Min or > RegionCode.Max)
            {
                regionCode = RegionCode.USA;
            }

            return SettingsResult.Success;
        }

        [CmifCommand(5)]
        // GetAvailableLanguageCodes2() -> (u32, buffer<nn::settings::LanguageCode, 6>)
        public SettingsResult GetAvailableLanguageCodes2([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<LanguageCode> codes, out uint count)
        {
            count = uint.Min((uint)codes.Length, (uint)SystemStateMgr.LanguageCodes.Length);

            for (int index = 0; index < count; index++)
            {
                codes[index] = SystemStateMgr.GetLanguageCode(index);
            }

            return SettingsResult.Success;
        }

        [CmifCommand(6)]
        // GetAvailableLanguageCodeCount2() -> u32
        public SettingsResult GetAvailableLanguageCodeCount2(out uint count)
        {
            count = (uint)SystemStateMgr.LanguageCodes.Length;

            return SettingsResult.Success;
        }

        [CmifCommand(7)] // 4.0.0+
        // GetKeyCodeMap() -> buffer<nn::kpr::KeyCodeMap, 0x16>
        public SettingsResult GetKeyCodeMap([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x1000)] out KeyCodeMap map)
        {
            return GetKeyCodeMapImpl(out map, 1);
        }

        [CmifCommand(8)] // 5.0.0+
        // GetQuestFlag() -> bool
        public SettingsResult GetQuestFlag(out bool flag)
        {
            flag = false;

            Logger.Stub?.PrintStub(LogClass.ServiceSet);

            return SettingsResult.Success;
        }

        [CmifCommand(9)] // 6.0.0+
        // GetKeyCodeMap2() -> buffer<nn::kpr::KeyCodeMap, 0x16>
        public SettingsResult GetKeyCodeMap2([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x1000)] out KeyCodeMap map)
        {
            return GetKeyCodeMapImpl(out map, 2);
        }

        [CmifCommand(11)] // 10.1.0+
        // GetDeviceNickName() -> buffer<nn::settings::system::DeviceNickName, 0x16>
        public SettingsResult GetDeviceNickName([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x80)] out DeviceNickName name)
        {
            name = default;
            
            Device.Current.System.State.DeviceNickName.Data.CopyTo(name.Data);

            return SettingsResult.Success;
        }

        private SettingsResult GetKeyCodeMapImpl(out KeyCodeMap map, int version)
        {
            byte[] keyCodeMap;

            switch (Device.Current.System.State.DesiredKeyboardLayout)
            {
                case KeyboardLayout.EnglishUs:

                    LanguageCode langCode = Device.Current.System.State.DesiredLanguageCode;

                    if (langCode.ByteValue == 0x736e61482d687a) // Zh-Hans
                    {
                        keyCodeMap = KeyCodeMaps.ChineseSimplified;
                    }
                    else if (langCode.ByteValue == 0x746e61482d687a) // Zh-Hant
                    {
                        keyCodeMap = KeyCodeMaps.ChineseTraditional;
                    }
                    else
                    {
                        keyCodeMap = KeyCodeMaps.EnglishUk;
                    }

                    break;
                case KeyboardLayout.EnglishUsInternational:
                    keyCodeMap = KeyCodeMaps.EnglishUsInternational;
                    break;
                case KeyboardLayout.EnglishUk:
                    keyCodeMap = KeyCodeMaps.EnglishUk;
                    break;
                case KeyboardLayout.French:
                    keyCodeMap = KeyCodeMaps.French;
                    break;
                case KeyboardLayout.FrenchCa:
                    keyCodeMap = KeyCodeMaps.FrenchCa;
                    break;
                case KeyboardLayout.Spanish:
                    keyCodeMap = KeyCodeMaps.Spanish;
                    break;
                case KeyboardLayout.SpanishLatin:
                    keyCodeMap = KeyCodeMaps.SpanishLatin;
                    break;
                case KeyboardLayout.German:
                    keyCodeMap = KeyCodeMaps.German;
                    break;
                case KeyboardLayout.Italian:
                    keyCodeMap = KeyCodeMaps.Italian;
                    break;
                case KeyboardLayout.Portuguese:
                    keyCodeMap = KeyCodeMaps.Portuguese;
                    break;
                case KeyboardLayout.Russian:
                    keyCodeMap = KeyCodeMaps.Russian;
                    break;
                case KeyboardLayout.Korean:
                    keyCodeMap = KeyCodeMaps.Korean;
                    break;
                case KeyboardLayout.ChineseSimplified:
                    keyCodeMap = KeyCodeMaps.ChineseSimplified;
                    break;
                case KeyboardLayout.ChineseTraditional:
                    keyCodeMap = KeyCodeMaps.ChineseTraditional;
                    break;
                default: // KeyboardLayout.Default
                    keyCodeMap = KeyCodeMaps.Default;
                    break;
            }

            if (version == 1 && Device.Current.System.State.DesiredKeyboardLayout == (long)KeyboardLayout.Default)
            {
                keyCodeMap[0] = 1;
            }

            map = MemoryMarshal.Read<KeyCodeMap>(keyCodeMap);
            
            return SettingsResult.Success;
        }
    }
}
