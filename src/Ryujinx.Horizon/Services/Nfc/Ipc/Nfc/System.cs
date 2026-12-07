using Ryujinx.Horizon.Sdk.Nfc.Detail;
using Ryujinx.Horizon.Sdk.Nfc.Types;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfc
{
    partial class System : User, ISystem
    {
        public System() : base(NfcPermissionLevel.System) { }
    }
}
