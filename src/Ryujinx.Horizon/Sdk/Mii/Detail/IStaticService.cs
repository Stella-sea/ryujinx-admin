using Ryujinx.Horizon.Sdk.Mii.Types;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Mii.Detail
{
    interface IStaticService : IServiceObject
    {
        public MiiResult GetDatabaseService(SpecialMiiKeyCode miiKeyCode, out IDatabaseService databaseService);
    }
}
