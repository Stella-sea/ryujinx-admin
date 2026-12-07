using Ryujinx.Horizon.Sdk.Account.Baas;
using Ryujinx.Horizon.Sdk.Account.Types;

namespace Ryujinx.Horizon.Services.Account.Account.Ipc
{
    partial class ManagerForSystemService : ManagerForApplication, IManagerForSystemService
    {
        public ManagerForSystemService(Uid userId) : base(userId) { }
    }
}
