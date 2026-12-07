using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Olsc.Srv
{
    interface IOlscServiceForApplication : IServiceObject
    {
        public OlscResult Initialize(ulong pid);
        public OlscResult GetSaveDataBackupSetting(Uid userId, out byte setting);
        public OlscResult SetSaveDataBackupSettingEnabled(Uid userId, bool enabled);
    }
}
