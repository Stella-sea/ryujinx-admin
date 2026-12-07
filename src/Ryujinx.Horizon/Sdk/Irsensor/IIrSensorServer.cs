using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Irsensor.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Irsensor
{
    interface IIrSensorServer : IServiceObject
    {
        public IrsensorResult ActivateIrsensor(AppletResourceUserId appletResourceUserId, ulong pid);
        public IrsensorResult DeactivateIrsensor(AppletResourceUserId appletResourceUserId, ulong pid);
        public IrsensorResult GetIrsensorSharedMemoryHandle(
            AppletResourceUserId appletResourceUserId, 
            ulong pid,
            out int sharedMemoryHandle);
        
        public IrsensorResult StopImageProcessor(
            ulong pid, 
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId);
        
        public IrsensorResult RunMomentProcessor(
            ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedMomentProcessorConfig packedMomentProcessorConfig);
        
        public IrsensorResult RunClusteringProcessor(
            ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedClusteringProcessorConfig packedClusteringProcessorConfig);
        
        public IrsensorResult RunImageTransferProcessor(
            ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedImageTransferProcessorConfig packedImageTransferProcessorConfig,
            ulong transferMemorySize,
            int transferMemoryHandle);

        public IrsensorResult GetImageTransferProcessorState(
            ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            out ImageTransferProcessorState imageTransferProcessorState,
            Span<byte> buffer);

        public IrsensorResult RunTeraPluginProcessor(
            ulong pid,
            IrCameraHandle irCameraHandle,
            PackedTeraPluginProcessorConfig packedTeraPluginProcessorConfig,
            AppletResourceUserId appletResourceUserId);
        
        public IrsensorResult GetNpadIrCameraHandle(NpadIdType npadIdType, out IrCameraHandle irCameraHandle);

        IrsensorResult CheckFirmwareVersion(
            IrCameraHandle irCameraHandle,
            PackedMcuVersion packedMcuVersion,
            AppletResourceUserId appletResourceUserId,
            ulong pid);

        public IrsensorResult StopImageProcessorAsync(
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            ulong pid);

        public IrsensorResult ActivateIrsensorWithFunctionLevel(
            AppletResourceUserId appletResourceUserId,
            PackedFunctionLevel packedFunctionLevel,
            ulong pid);
    }
}
