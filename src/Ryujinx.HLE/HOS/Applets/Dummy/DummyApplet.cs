using Microsoft.IO;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Services.AppletManager;
using System;
using System.IO;

namespace Ryujinx.HLE.HOS.Applets.Dummy
{
    internal class DummyApplet : IApplet
    {
        private AppletSession _normalSession;

        public event EventHandler AppletStateChanged;

        public Result Start(AppletSession normalSession, AppletSession interactiveSession)
        {
            _normalSession = normalSession;
            _normalSession.Push(BuildResponse());
            AppletStateChanged?.Invoke(this, null);
            AmService.AppletManager.ReturnFocus();
            return Result.Success;
        }

        private static byte[] BuildResponse()
        {
            using RecyclableMemoryStream stream = MemoryStreamManager.Shared.GetStream();
            using BinaryWriter writer = new(stream);
            writer.Write((ulong)Result.Success);
            return stream.ToArray();
        }
    }
}
