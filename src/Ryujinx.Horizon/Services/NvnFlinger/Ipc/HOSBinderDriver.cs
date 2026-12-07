using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.HosBinder;
using Ryujinx.Horizon.Sdk.HosBinder.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Visrv;
using System;

namespace Ryujinx.Horizon.Services.NvnFlinger.Ipc
{
    partial class HOSBinderDriver : IHOSBinderDriver
    {
        [CmifCommand(0)]
        // TransactParcel(s32, u32, u32, buffer<unknown, 5, 0>) -> buffer<unknown, 6, 0>
        public ViResult TransactParcel(
            int binderId,
            uint code,
            uint flags,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> input,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> reply)
        {
            IBinder binder = HOSBinderManager.GetBinderObjectById(binderId);

            if (binder == null)
            {
                Logger.Error?.Print(LogClass.SurfaceFlinger, $"Invalid binder id {binderId}");

                return ViResult.Success;
            }

            return (ViResult)binder.OnTransact(code, flags, input, reply);
        }

        [CmifCommand(1)]
        // AdjustRefcount(s32, s32, s32)
        public ViResult AdjustRefcount(int binderId, int addVal, int type)
        {
            IBinder binder = HOSBinderManager.GetBinderObjectById(binderId);

            if (binder == null)
            {
                Logger.Error?.Print(LogClass.SurfaceFlinger, $"Invalid binder id {binderId}");

                return ViResult.Success;
            }

            return (ViResult)binder.AdjustRefcount(addVal, type);
        }

        [CmifCommand(2)]
        // GetNativeHandle(s32, s32) -> handle<copy>
        public ViResult GetNativeHandle(int binderId, uint typeId, [CopyHandle] out int handle)
        {
            handle = 0;
            
            IBinder binder = HOSBinderManager.GetBinderObjectById(binderId);
            KReadableEvent readableEvent = null;

            if (binder == null)
            {
                Logger.Error?.Print(LogClass.SurfaceFlinger, $"Invalid binder id {binderId}");
                
                return ViResult.Success;
            }
            
            binder.GetNativeHandle(typeId, out readableEvent);

            if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(readableEvent, out handle) != Result.Success)
            {
                throw new InvalidOperationException("Out of handles!");
            }

            return ViResult.Success;
        }

        [CmifCommand(3)] // 3.0.0+
        // TransactParcelAuto(s32, u32, u32, buffer<unknown, 21, 0>) -> buffer<unknown, 22, 0>
        public ViResult TransactParcelAuto(
            int binderId,
            uint code,
            uint flags,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> input,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> reply)
        {
            IBinder binder = HOSBinderManager.GetBinderObjectById(binderId);

            if (binder == null)
            {
                Logger.Error?.Print(LogClass.SurfaceFlinger, $"Invalid binder id {binderId}");

                return ViResult.Success;
            }

            return (ViResult)binder.OnTransact(code, flags, input, reply);
        }
    }
}
