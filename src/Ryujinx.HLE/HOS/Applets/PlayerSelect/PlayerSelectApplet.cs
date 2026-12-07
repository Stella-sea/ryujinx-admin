using Microsoft.IO;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Services.AppletManager;
using System;
using System.IO;

namespace Ryujinx.HLE.HOS.Applets.PlayerSelect
{
    internal class PlayerSelectApplet : IApplet
    {
        private AppletSession _normalSession;
#pragma warning disable IDE0052 // Remove unread private member
        private AppletSession _interactiveSession;
#pragma warning restore IDE0052

        public event EventHandler AppletStateChanged;

        public Result Start(AppletSession normalSession, AppletSession interactiveSession)
        {
            _normalSession = normalSession;
            _interactiveSession = interactiveSession;

            UserProfile selected = Switch.Current.UIHandler.ShowPlayerSelectDialog();
            if (selected == null)
            {
                _normalSession.Push(BuildResponse());
            }
            else if (selected.UserId == new Uid("00000000000000000000000000000080"))
            {
                _normalSession.Push(BuildGuestResponse());
            }
            else
            {
                _normalSession.Push(BuildResponse(selected));
            }

            AppletStateChanged?.Invoke(this, null);

            AmService.AppletManager.ReturnFocus();

            return Result.Success;
        }

        private static byte[] BuildResponse(UserProfile selectedUser)
        {
            using RecyclableMemoryStream stream = MemoryStreamManager.Shared.GetStream();
            using BinaryWriter writer = new(stream);

            writer.Write((ulong)PlayerSelectResult.Success);

            selectedUser.UserId.Write(writer);

            return stream.ToArray();
        }

        private static byte[] BuildGuestResponse()
        {
            using RecyclableMemoryStream stream = MemoryStreamManager.Shared.GetStream();
            using BinaryWriter writer = new(stream);

            writer.Write(new byte());

            return stream.ToArray();
        }

        private static byte[] BuildResponse()
        {
            using RecyclableMemoryStream stream = MemoryStreamManager.Shared.GetStream();
            using BinaryWriter writer = new(stream);

            writer.Write((ulong)PlayerSelectResult.Failure);

            return stream.ToArray();
        }
    }
}
