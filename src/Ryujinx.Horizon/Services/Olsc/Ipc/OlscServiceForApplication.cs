using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Olsc;
using Ryujinx.Horizon.Sdk.Olsc.Srv;
using Ryujinx.Horizon.Sdk.Sf;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Services.Olsc.Ipc
{
    partial class OlscServiceForApplication : IOlscServiceForApplication
    {
        private bool _initialized;
        private Dictionary<Uid, bool> _saveDataBackupSettingDatabase;
        
        [CmifCommand(0)]
        // Initialize(pid)
        public OlscResult Initialize([ClientProcessId] ulong pid)
        {
            // NOTE: Service call arp:r GetApplicationInstanceUnregistrationNotifier with the pid and initialize some internal struct.
            //       Since we will not support online savedata backup, it's fine to stub it for now.

            _saveDataBackupSettingDatabase = new Dictionary<Uid, bool>();

            _initialized = true;

            Logger.Stub?.PrintStub(LogClass.ServiceOlsc);

            return OlscResult.Success;
        }

        [CmifCommand(13)]
        // GetSaveDataBackupSetting(nn::account::Uid) -> u8
        public OlscResult GetSaveDataBackupSetting(Uid userId, out byte setting)
        {
            setting = 0;

            if (!_initialized)
            {
                return OlscResult.NotInitialized;
            }

            if (userId == default)
            {
                return OlscResult.NullArgument;
            }

            if (_saveDataBackupSettingDatabase.TryGetValue(userId, out bool enabled) && enabled)
            {
                setting = 1; // TODO: Determine value.
            }
            else
            {
                setting = 2; // TODO: Determine value.
            }

            // NOTE: Since we will not support online savedata backup, it's fine to stub it for now.

            Logger.Stub?.PrintStub(LogClass.ServiceOlsc, new { userId });

            return OlscResult.Success;
        }

        [CmifCommand(14)]
        // SetSaveDataBackupSettingEnabled(nn::account::Uid, bool)
        public OlscResult SetSaveDataBackupSettingEnabled(Uid userId, bool enabled)
        {
            if (!_initialized)
            {
                return OlscResult.NotInitialized;
            }

            if (userId == default)
            {
                return OlscResult.NullArgument;
            }

            _saveDataBackupSettingDatabase[userId] = enabled;

            // NOTE: Since we will not support online savedata backup, it's fine to stub it for now.

            Logger.Stub?.PrintStub(LogClass.ServiceOlsc, new { userId, enabled });

            return OlscResult.Success;
        }
    }
}
