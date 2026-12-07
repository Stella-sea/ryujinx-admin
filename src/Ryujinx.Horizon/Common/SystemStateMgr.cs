using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Settings.System;
using Ryujinx.Horizon.Sdk.Settings.Types;
using System;
using System.Text;

namespace Ryujinx.Horizon.Common
{
    public class SystemStateMgr
    {
        public static string[] LanguageCodes =
        [
            "ja",
            "en-US",
            "fr",
            "de",
            "it",
            "es",
            "zh-CN",
            "ko",
            "nl",
            "pt",
            "ru",
            "zh-TW",
            "en-GB",
            "fr-CA",
            "es-419",
            "zh-Hans",
            "zh-Hant",
            "pt-BR",
            "pl",
            "th"
        ];

        public KeyboardLayout DesiredKeyboardLayout { get; private set; }

        public Language DesiredSystemLanguage { get; private set; }

        public LanguageCode DesiredLanguageCode { get; private set; }

        public uint DesiredRegionCode { get; private set; }

        public TitleLanguage DesiredTitleLanguage { get; private set; }

        public bool DockedMode { get; set; }

        public ColorSet ThemeColor { get; set; }

        public DeviceNickName DeviceNickName { get; set; }

        public SystemStateMgr()
        {
            // TODO: Let user specify fields.
            DesiredKeyboardLayout = KeyboardLayout.Default;
            DeviceNickName = new DeviceNickName("Ryujinx's Switch");
        }

        public void SetLanguage(Language language)
        {
            DesiredSystemLanguage = language;
            DesiredLanguageCode = GetLanguageCode((int)DesiredSystemLanguage);

            DesiredTitleLanguage = language switch
            {
                Language.Taiwanese or
                    Language.TraditionalChinese => TitleLanguage.TraditionalChinese,
                Language.Chinese or
                    Language.SimplifiedChinese => TitleLanguage.SimplifiedChinese,
                _ => Enum.Parse<TitleLanguage>(Enum.GetName(language)!),
            };
        }

        public void SetRegion(RegionCode region)
        {
            DesiredRegionCode = (uint)region;
        }

        public static LanguageCode GetLanguageCode(int index)
        {
            if ((uint)index >= LanguageCodes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            LanguageCode code = default;
            
            Encoding.ASCII.GetBytes(LanguageCodes[index], code.Value.AsSpan());
            
            return code;
        }
    }
}
