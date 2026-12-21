using Ryujinx.Common;
using Ryujinx.Common.Logging;
using Ryujinx.Common.Memory;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Am.Types;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.HosBinder;
using Ryujinx.Horizon.Sdk.HosBinder.Types;
using Ryujinx.Horizon.Sdk.HosBinder.Types.Color;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Visrv;
using Ryujinx.Horizon.Sdk.Visrv.Sf;
using Ryujinx.Horizon.Sdk.Visrv.Types;
using Ryujinx.Horizon.Services.AppletManager;
using Ryujinx.Horizon.Services.NvnFlinger;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Ryujinx.Horizon.Services.Display.Vi.Ipc
{
    partial class ApplicationDisplayService : IApplicationDisplayService
    {
        private readonly ViPermission _permission;

        private class DisplayState
        {
            public int RetrievedEventsCount;
        }

        private readonly List<DisplayInfo> _displayInfo;
        private readonly Dictionary<ulong, DisplayState> _openDisplays;

        public ApplicationDisplayService(ViPermission permission)
        {
            _permission = permission;
            _displayInfo = [];
            _openDisplays = new Dictionary<ulong, DisplayState>();

            void AddDisplayInfo(string name, bool layerLimitEnabled, ulong layerLimitMax, ulong width, ulong height)
            {
                DisplayInfo displayInfo = new()
                {
                    Name = new DisplayName(),
                    LayerLimitEnabled = layerLimitEnabled,
                    Padding = new Array7<byte>(),
                    LayerLimitMax = layerLimitMax,
                    Width = width,
                    Height = height,
                };

                Encoding.ASCII.GetBytes(name).AsSpan().CopyTo(displayInfo.Name.Buffer.AsSpan());

                _displayInfo.Add(displayInfo);
            }

            AddDisplayInfo("Default", true, 1, 1920, 1080);
            AddDisplayInfo("External", true, 1, 1920, 1080);
            AddDisplayInfo("Edid", true, 1, 0, 0);
            AddDisplayInfo("Internal", true, 1, 1920, 1080);
            AddDisplayInfo("Null", false, 0, 1920, 1080);
        }

        [CmifCommand(100)]
        // GetRelayService() -> object<nns::hosbinder::IHOSBinderDriver>
        // All permission levels are allowed to call this
        public ViResult GetRelayService(out IHOSBinderDriver relayService)
        {
            relayService = new RelayServiceImpl();

            return ViResult.Success;
        }

        [CmifCommand(101)]
        // GetSystemDisplayService() -> object<nn::visrv::sf::ISystemDisplayService>
        // Only System and Manager permission levels are allowed to call this
        public ViResult GetSystemDisplayService(out ISystemDisplayService systemDisplayService)
        {
            systemDisplayService = null;
            
            if (_permission < ViPermission.System)
            {
                return ViResult.PermissionDenied;
            }

            systemDisplayService = new SystemDisplayService(this);

            return ViResult.Success;
        }

        [CmifCommand(102)]
        // GetManagerDisplayService() -> object<nn::visrv::sf::IManagerDisplayService>
        // Only Manager permission level is allowed to call this
        public ViResult GetManagerDisplayService(out IManagerDisplayService managerDisplayService)
        {
            managerDisplayService = null;
            
            if (_permission < ViPermission.Manager)
            {
                return ViResult.PermissionDenied;
            }

            managerDisplayService = new ManagerDisplayService(this);

            return ViResult.Success;
        }

        [CmifCommand(103)] // 2.0.0+
        // GetIndirectDisplayTransactionService() -> object<nns::hosbinder::IHOSBinderDriver>
        // Only System and Manager permission levels are allowed to call this
        public ViResult GetIndirectDisplayTransactionService(out IHOSBinderDriver indirectDisplayTransactionService)
        {
            indirectDisplayTransactionService = null;
            
            if (_permission < ViPermission.System)
            {
                return ViResult.PermissionDenied;
            }

            indirectDisplayTransactionService = new IndirectDisplayTransactionServiceImpl();

            return ViResult.Success;
        }

        [CmifCommand(1000)]
        // ListDisplays() -> (u64 count, buffer<nn::vi::DisplayInfo, 6>)
        public ViResult ListDisplays(out ulong count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<DisplayInfo> displayInfo)
        {
            // TODO: Determine when more than one display is needed.
            count = 1;

            for (int i = 0; i < (int)count; i++)
            {
                displayInfo[i] = _displayInfo[i];
            }

            return ViResult.Success;
        }

        [CmifCommand(1010)]
        // OpenDisplay(nn::vi::DisplayName) -> u64 display_id
        public ViResult OpenDisplay(DisplayName name, out ulong displayId)
        {
            return OpenDisplayImpl(StringUtils.ReadAsciiString(name.Buffer.AsSpan(), out _), out displayId);
        }

        [CmifCommand(1011)]
        // OpenDefaultDisplay() -> u64 display_id
        public ViResult OpenDefaultDisplay(out ulong displayId)
        {
            return OpenDisplayImpl("Default", out displayId);
        }

        private ViResult OpenDisplayImpl(string name, out ulong displayId)
        {
            displayId = 0;
            
            if (name == string.Empty)
            {
                return ViResult.InvalidValue;
            }

            int index = _displayInfo.FindIndex(display => Encoding.ASCII.GetString(display.Name.Buffer.AsSpan()).Trim('\0') == name);

            if (index == -1)
            {
                return ViResult.InvalidValue;
            }

            displayId = (ulong)index;

            if (!_openDisplays.TryAdd(displayId, new DisplayState()))
            {
                return ViResult.AlreadyOpened;
            }

            return ViResult.Success;
        }

        [CmifCommand(1020)]
        // CloseDisplay(u64 display_id)
        public ViResult CloseDisplay(ulong displayId)
        {
            if (!_openDisplays.Remove(displayId))
            {
                return ViResult.InvalidValue;
            }

            return ViResult.Success;
        }

        [CmifCommand(1101)]
        // SetDisplayEnabled(u32 enabled_bool, u64 display_id)
        public ViResult SetDisplayEnabled(uint enabled, ulong displayId)
        {
            // NOTE: Stubbed in original service.
            return ViResult.Success;
        }

        [CmifCommand(1102)]
        // GetDisplayResolution(u64 display_id) -> (u64 width, u64 height)
        public ViResult GetDisplayResolution(ulong displayId, out ulong width, out ulong height)
        {
            // NOTE: Not used in original service.
            // ulong displayId = context.RequestData.ReadUInt64();

            // NOTE: Returns ResultCode.InvalidArguments if width and height pointer are null, doesn't occur in our case.

            // NOTE: Values are hardcoded in original service.
            width = 1280;
            height = 720;

            return ViResult.Success;
        }

        [CmifCommand(2020)]
        // OpenLayer(nn::vi::DisplayName, u64, nn::applet::AppletResourceUserId, pid) -> (u64, buffer<bytes, 6>)
        public ViResult OpenLayer(
            [ClientProcessId] ulong pid,
            DisplayName name, 
            ulong layerId, 
            AppletResourceUserId appletResourceUserId, 
            out ulong nativeWindowSize, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> nativeWindow)
        {
            nativeWindowSize = 0;
            
            // TODO: support multi display.
            ViResult result = NvnFlingerService.SurfaceFlinger.OpenLayer(pid, layerId, out IBinder producer);

            if (result != ViResult.Success)
            {
                return result;
            }

            NvnFlingerService.SurfaceFlinger.SetRenderLayer(layerId);

            using Parcel parcel = new(0x28, 0x4);

            parcel.WriteObject(producer, "dispdrv\0");

            ReadOnlySpan<byte> parcelData = parcel.Finish();

            parcelData.CopyTo(nativeWindow);

            nativeWindowSize = (ulong)parcelData.Length;

            return ViResult.Success;
        }

        [CmifCommand(2021)]
        // CloseLayer(u64)
        public ViResult CloseLayer(ulong layerId)
        {
            return NvnFlingerService.SurfaceFlinger.CloseLayer(layerId);
        }

        [CmifCommand(2030)]
        // CreateStrayLayer(u32, u64) -> (u64, u64, buffer<bytes, 6>)
        public ViResult CreateStrayLayer(
            uint layerFlags, 
            ulong displayId, 
            out ulong layerId,
            out ulong nativeWindowSize, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> nativeWindow)
        {
            // TODO: support multi display.
            IBinder producer = NvnFlingerService.SurfaceFlinger.CreateLayer(out layerId, 0, LayerState.Stray);

            NvnFlingerService.SurfaceFlinger.SetRenderLayer(layerId);

            using Parcel parcel = new(0x28, 0x4);

            parcel.WriteObject(producer, "dispdrv\0");

            ReadOnlySpan<byte> parcelData = parcel.Finish();

            parcelData.CopyTo(nativeWindow);

            nativeWindowSize = (ulong)parcelData.Length;

            return ViResult.Success;
        }

        [CmifCommand(2031)]
        // DestroyStrayLayer(u64)
        public ViResult DestroyStrayLayer(ulong layerId)
        {
            return NvnFlingerService.SurfaceFlinger.DestroyStrayLayer(layerId);
        }

        [CmifCommand(2101)]
        // SetLayerScalingMode(u32, u64)
        public ViResult SetLayerScalingMode(SourceScalingMode sourceScalingMode, ulong layerId)
        {
            /*
            uint  sourceScalingMode = context.RequestData.ReadUInt32();
            ulong layerId           = context.RequestData.ReadUInt64();
            */
            // NOTE: Original service converts SourceScalingMode to DestinationScalingMode but does nothing with the converted value.

            return ViResult.Success;
        }

        [CmifCommand(2102)] // 5.0.0+
        // ConvertScalingMode(u32 source_scaling_mode) -> u64 destination_scaling_mode
        public ViResult ConvertScalingMode(SourceScalingMode sourceScalingMode, out DestinationScalingMode destinationScalingMode)
        {
            destinationScalingMode = default;

            DestinationScalingMode? convertedScalingMode = sourceScalingMode switch
            {
                SourceScalingMode.None => DestinationScalingMode.None,
                SourceScalingMode.Freeze => DestinationScalingMode.Freeze,
                SourceScalingMode.ScaleAndCrop => DestinationScalingMode.ScaleAndCrop,
                SourceScalingMode.ScaleToWindow => DestinationScalingMode.ScaleToWindow,
                SourceScalingMode.PreserveAspectRatio => DestinationScalingMode.PreserveAspectRatio,
                _ => null,
            };

            if (!convertedScalingMode.HasValue)
            {
                // Scaling mode out of the range of valid values.
                return ViResult.InvalidArguments;
            }

            if (sourceScalingMode is not SourceScalingMode.ScaleToWindow and not SourceScalingMode.PreserveAspectRatio)
            {
                // Invalid scaling mode specified.
                return ViResult.InvalidScalingMode;
            }

            destinationScalingMode = convertedScalingMode.Value;

            return ViResult.Success;
        }

        private ulong GetA8B8G8R8LayerSize(int width, int height, out int pitch, out ulong alignment)
        {
            const ulong DefaultAlignment = 0x1000;
            const ulong DefaultSize = 0x20000;

            alignment = DefaultAlignment;
            pitch = BitUtils.AlignUp(BitUtils.DivRoundUp(width * 32, 8), 64);

            ulong memorySize = (ulong)(pitch * BitUtils.AlignUp(height, 64));
            ulong requiredMemorySize = BitUtils.AlignUp(memorySize, alignment);

            return (requiredMemorySize + DefaultSize - 1) / DefaultSize * DefaultSize;
        }

        [CmifCommand(2450)]
        // GetIndirectLayerImageMap(s64 width, s64 height, u64 handle, nn::applet::AppletResourceUserId, pid) -> (s64, s64, buffer<bytes, 0x46>)
        public ViResult GetIndirectLayerImageMap(
            [ClientProcessId] ulong pid,
            long layerWidth,
            long layerHeight,
            long layerHandle,
            AppletResourceUserId appletResourceUserId,
            out long width,
            out long height,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.MapTransferAllowsNonSecure)] Span<byte> buffer)
        {
            width = 0;
            height = 0;
            
            // The size of the layer buffer should be an aligned multiple of width * height
            // because it was created using GetIndirectLayerImageRequiredMemoryInfo as a guide.

            // Get the pitch of the layer that is necessary to render correctly.
            ulong size = GetA8B8G8R8LayerSize((int)layerWidth, (int)layerHeight, out int pitch, out _);

            Debug.Assert((ulong)buffer.Length == size);

            RenderingSurfaceInfo surfaceInfo = new(ColorFormat.A8B8G8R8, (uint)layerWidth, (uint)layerHeight, (uint)pitch, (uint)buffer.Length);

            // Get the applet associated with the handle.
            object appletObject = AmService.AppletManager.IndirectLayerHandles.GetData((int)layerHandle);

            if (appletObject == null)
            {
                Logger.Error?.Print(LogClass.ServiceVi, $"Indirect layer handle {layerHandle} does not match any applet");

                return ViResult.Success;
            }

            Debug.Assert(appletObject is IApplet);

            IApplet applet = appletObject as IApplet;

            if (!applet.DrawTo(surfaceInfo, buffer))
            {
                Logger.Warning?.Print(LogClass.ServiceVi, $"Applet did not draw on indirect layer handle {layerHandle}");

                return ViResult.Success;
            }

            width = layerWidth;
            height = layerHeight;

            return ViResult.Success;
        }

        [CmifCommand(2460)]
        // GetIndirectLayerImageRequiredMemoryInfo(u64 width, u64 height) -> (u64 size, u64 alignment)
        public ViResult GetIndirectLayerImageRequiredMemoryInfo(
            ulong width, 
            ulong height, 
            out ulong size,
            out ulong alignment)
        {
            size = 0;
            alignment = 0;
            
            /*
            // Doesn't occur in our case.
            if (sizePtr == null || address_alignmentPtr == null)
            {
                return ResultCode.InvalidArguments;
            }
            */

            int w = (int)width;
            int h = (int)height;

            if (h < 0 || w < 0)
            {
                return ViResult.InvalidLayerSize;
            }
            else
            {
                /*
                // Doesn't occur in our case.
                if (!service_initialized)
                {
                    return ResultCode.InvalidArguments;
                }
                */

                // NOTE: The official service setup a A8B8G8R8 texture with a linear layout and then query its size.
                //       As we don't need this texture on the emulator, we can just simplify this logic and directly
                //       do a linear layout size calculation. (stride * height * bytePerPixel)
                size = GetA8B8G8R8LayerSize(w, h, out _, out alignment);
            }

            return ViResult.Success;
        }

        [CmifCommand(5202)]
        // GetDisplayVsyncEvent(u64) -> handle<copy>
        public ViResult GetDisplayVSyncEvent(ulong displayId, [CopyHandle] out int eventHandle)
        {
            eventHandle = 0;
            
            if (!_openDisplays.TryGetValue(displayId, out DisplayState displayState))
            {
                return ViResult.InvalidValue;
            }

            if (displayState.RetrievedEventsCount > 0)
            {
                return ViResult.PermissionDenied;
            }

            displayState.RetrievedEventsCount++;
            eventHandle = DisplayService.GetVsyncEventHandle();

            return ViResult.Success;
        }
    }
}
