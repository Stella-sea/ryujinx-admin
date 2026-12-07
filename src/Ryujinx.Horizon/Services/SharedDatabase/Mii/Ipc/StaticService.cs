using Ryujinx.Horizon.Sdk.Mii;
using Ryujinx.Horizon.Sdk.Mii.Detail;
using Ryujinx.Horizon.Sdk.Mii.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.SharedDatabase.Mii.Ipc
{
    partial class StaticService : IStaticService
    {
        private readonly bool _isSystem;

        public StaticService(bool isSystem)
        {
            _isSystem = isSystem;
        }

        [CmifCommand(0)]
        // GetDatabaseService(u32 mii_key_code) -> object<nn::mii::detail::IDatabaseService>
        public MiiResult GetDatabaseService(SpecialMiiKeyCode miiKeyCode, out IDatabaseService databaseService)
        {
            databaseService = new DatabaseService(_isSystem, miiKeyCode);

            return MiiResult.Success;
        }
    }
}
