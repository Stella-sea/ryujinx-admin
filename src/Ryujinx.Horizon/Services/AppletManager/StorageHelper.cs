using Microsoft.IO;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Sdk.Account.Types;
using System.IO;

namespace Ryujinx.Horizon.Services.AppletManager
{
    public class StorageHelper
    {
        private const uint LaunchParamsMagic = 0xc79497ca;

        public static byte[] MakeLaunchParams(UserProfile userProfile)
        {
            // Size needs to be at least 0x88 bytes otherwise application errors.
            using RecyclableMemoryStream ms = MemoryStreamManager.Shared.GetStream();
            BinaryWriter writer = new(ms);

            ms.SetLength(0x88);

            writer.Write(LaunchParamsMagic);
            writer.Write(1);  // IsAccountSelected? Only lower 8 bits actually used.
            userProfile.UserId.Write(writer);

            return ms.ToArray();
        }
    }
}
