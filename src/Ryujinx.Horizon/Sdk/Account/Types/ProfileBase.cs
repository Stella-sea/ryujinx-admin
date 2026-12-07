using Ryujinx.Common.Memory;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x38)]
    public struct ProfileBase
    {
        public Uid UserId;
        public long Timestamp;
        public Array32<byte> NickName;
    }
}
