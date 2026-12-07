using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.HosBinder.Types;
using Ryujinx.Memory;
using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Am.Types
{
    public interface IApplet
    {
        event EventHandler AppletStateChanged;

        Result Start(AppletSession normalSession, AppletSession interactiveSession);

        Result GetResult() => Result.Success;

        bool DrawTo(RenderingSurfaceInfo surfaceInfo, IVirtualMemoryManager destination, ulong position) => false;
        bool DrawTo(RenderingSurfaceInfo surfaceInfo, Span<byte> destination) => false;

        static T ReadStruct<T>(ReadOnlySpan<byte> data) where T : unmanaged => MemoryMarshal.Cast<byte, T>(data)[0];
    }
}
