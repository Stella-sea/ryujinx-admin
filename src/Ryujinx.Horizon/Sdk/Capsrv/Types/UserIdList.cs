using LibHac.Account;
using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Capsrv.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x88)]
    public struct UserIdList
    {
        public Array8<Uid> UserIds;
        public byte TotalUserIds;
    }
}
