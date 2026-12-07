using Ryujinx.Horizon.Sdk.Nsd.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Nsd.Detail
{
    interface IManager : IServiceObject
    {
        public NsdResult GetSettingUrl(out Url url);
        public NsdResult GetSettingName(out SettingName settingName);
        public NsdResult GetEnvironmentIdentifier(out EnvironmentIdentifier environmentIdentifier);
        public NsdResult GetDeviceId(out DeviceId deviceId);
        public NsdResult DeleteSettings(uint deleteMode);
        public NsdResult ImportSettings(Span<byte> unknownIn, Span<byte> unknownOut);
        public NsdResult SetChangeEnvironmentIdentifierDisabled(bool disabled);
        public NsdResult Resolve(in Fqdn fqdnIn, out Fqdn fqdnOut);
        public NsdResult ResolveEx(in Fqdn fqdnIn, out Fqdn fqdnOut, out NsdResult errorCode);
        public NsdResult GetNasServiceSetting(out NasServiceSetting setting, in NasServiceName name);
        public NsdResult GetNasServiceSettingEx(out NasServiceSetting setting, in NasServiceName name, out NsdResult errorCode);
        public NsdResult GetNasRequestFqdn(out Fqdn fqdn);
        public NsdResult GetNasRequestFqdnEx(out Fqdn fqdn, out NsdResult errorCode);
        public NsdResult GetNasApiFqdn(out Fqdn fqdn);
        public NsdResult GetNasApiFqdnEx(out Fqdn fqdn, out NsdResult errorCode);
        public NsdResult GetCurrentSetting(out SaveData saveData);
        public NsdResult WriteTestParameter(Span<byte> data);
        public NsdResult ReadTestParameter(Span<byte> data);
        public NsdResult ReadSaveDataFromFsForTest(out SaveData saveData);
        public NsdResult WriteSaveDataToFsForTest(in SaveData saveData);
        public NsdResult DeleteSaveDataOfFsForTest();
        public NsdResult IsChangeEnvironmentIdentifierDisabled(out bool disabled);
        public NsdResult SetWithoutDomainExchangeFqdns(Span<Fqdn> fqdns);
        public NsdResult GetApplicationServerEnvironmentType(out byte environmentType);
        public NsdResult SetApplicationServerEnvironmentType(byte environmentType);
        public NsdResult DeleteApplicationServerEnvironmentType();
    }
}
