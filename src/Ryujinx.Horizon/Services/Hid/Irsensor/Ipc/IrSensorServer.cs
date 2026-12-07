using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Hid;
using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Irsensor;
using Ryujinx.Horizon.Sdk.Irsensor.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Hid.Irsensor.Ipc
{
    partial class IrSensorServer : IIrSensorServer
    {
        private int _irsensorSharedMemoryHandle = 0;

        [CmifCommand(302)]
        // ActivateIrsensor(nn::applet::AppletResourceUserId, pid)
        public IrsensorResult ActivateIrsensor(AppletResourceUserId appletResourceUserId, [ClientProcessId] ulong pid)
        {
            // NOTE: This seems to initialize the shared memory for irs service.

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId });

            return IrsensorResult.Success;
        }

        [CmifCommand(303)]
        // DeactivateIrsensor(nn::applet::AppletResourceUserId, pid)
        public IrsensorResult DeactivateIrsensor(AppletResourceUserId appletResourceUserId, [ClientProcessId] ulong pid)
        {
            // NOTE: This seems to deinitialize the shared memory for irs service.

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId });

            return IrsensorResult.Success;
        }

        [CmifCommand(304)]
        // GetIrsensorSharedMemoryHandle(nn::applet::AppletResourceUserId, pid) -> handle<copy>
        public IrsensorResult GetIrsensorSharedMemoryHandle(
            AppletResourceUserId appletResourceUserId, 
            [ClientProcessId] ulong pid,
            [CopyHandle] out int sharedMemoryHandle)
        {
            // NOTE: Shared memory should use the appletResourceUserId.
            // ulong appletResourceUserId = context.RequestData.ReadUInt64();

            if (_irsensorSharedMemoryHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(HidService.IrSensorImpl.IrSensorSharedMem, out _irsensorSharedMemoryHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            sharedMemoryHandle = _irsensorSharedMemoryHandle;

            return IrsensorResult.Success;
        }

        [CmifCommand(305)]
        // StopImageProcessor(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId)
        public IrsensorResult StopImageProcessor(
            [ClientProcessId] ulong pid, 
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId)
        {
            CheckCameraHandle(irCameraHandle);

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType });

            return IrsensorResult.Success;
        }

        [CmifCommand(306)]
        // RunMomentProcessor(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, PackedMomentProcessorConfig)
        public IrsensorResult RunMomentProcessor(
            [ClientProcessId] ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedMomentProcessorConfig packedMomentProcessorConfig)
        {
            CheckCameraHandle(irCameraHandle);

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType, packedMomentProcessorConfig.ExposureTime });

            return IrsensorResult.Success;
        }

        [CmifCommand(307)]
        // RunClusteringProcessor(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, PackedClusteringProcessorConfig)
        public IrsensorResult RunClusteringProcessor(
            [ClientProcessId] ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedClusteringProcessorConfig packedClusteringProcessorConfig)
        {
            CheckCameraHandle(irCameraHandle);

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType, packedClusteringProcessorConfig.ExposureTime });

            return IrsensorResult.Success;
        }

        [CmifCommand(308)]
        // RunImageTransferProcessor(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, PackedImageTransferProcessorConfig, u64 TransferMemorySize, TransferMemoryHandle)
        public IrsensorResult RunImageTransferProcessor(
            [ClientProcessId] ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            PackedImageTransferProcessorConfig packedImageTransferProcessorConfig,
            ulong transferMemorySize,
            [CopyHandle] int transferMemoryHandle)
        {
            CheckCameraHandle(irCameraHandle);

            // TODO: Handle the Transfer Memory.

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType, packedImageTransferProcessorConfig.ExposureTime });

            return IrsensorResult.Success;
        }

        [CmifCommand(309)]
        // GetImageTransferProcessorState(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, buffer<bytes, 0x6>) -> nn::irsensor::ImageTransferProcessorState
        public IrsensorResult GetImageTransferProcessorState(
            [ClientProcessId] ulong pid,
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            out ImageTransferProcessorState imageTransferProcessorState,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            imageTransferProcessorState = default;
            
            if (buffer.Length == 0)
            {
                return IrsensorResult.InvalidBufferSize;
            }

            CheckCameraHandle(irCameraHandle);

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType });

            // TODO: Uses the buffer to copy the JoyCon IR data (by using a JoyCon driver) and update the following struct.
            imageTransferProcessorState = new ImageTransferProcessorState()
            {
                SamplingNumber = 0,
                AmbientNoiseLevel = 0,
            };

            return IrsensorResult.Success;
        }

        [CmifCommand(310)]
        // RunTeraPluginProcessor(pid, nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, PackedTeraPluginProcessorConfig)
        public IrsensorResult RunTeraPluginProcessor(
            [ClientProcessId] ulong pid,
            IrCameraHandle irCameraHandle,
            PackedTeraPluginProcessorConfig packedTeraPluginProcessorConfig,
            AppletResourceUserId appletResourceUserId)
        {
            CheckCameraHandle(irCameraHandle);

            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle.PlayerNumber, irCameraHandle.DeviceType, packedTeraPluginProcessorConfig.RequiredMcuVersion });

            return IrsensorResult.Success;
        }

        [CmifCommand(311)]
        // GetNpadIrCameraHandle(u32) -> nn::irsensor::IrCameraHandle
        public IrsensorResult GetNpadIrCameraHandle(NpadIdType npadIdType, out IrCameraHandle irCameraHandle)
        {
            irCameraHandle = default;
            
            if (npadIdType is > NpadIdType.Player8 and
                not NpadIdType.Unknown and
                not NpadIdType.Handheld)
            {
                return IrsensorResult.NpadIdOutOfRange;
            }

            irCameraHandle = new IrCameraHandle
            {
                PlayerNumber = (byte)HidUtils.GetIndexFromNpadIdType(npadIdType),
            };

            // NOTE: If the irCameraHandle pointer is null this error is returned, Doesn't occur in our case.
            //       return ResultCode.HandlePointerIsNull;

            return IrsensorResult.Success;
        }

        [CmifCommand(314)] // 3.0.0+
        // CheckFirmwareVersion(nn::irsensor::IrCameraHandle, nn::irsensor::PackedMcuVersion, nn::applet::AppletResourceUserId, pid)
        public IrsensorResult CheckFirmwareVersion(
            IrCameraHandle irCameraHandle,
            PackedMcuVersion packedMcuVersion,
            AppletResourceUserId appletResourceUserId,
            [ClientProcessId] ulong pid)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle, packedMcuVersion });

            return IrsensorResult.Success;
        }

        [CmifCommand(318)] // 4.0.0+
        // StopImageProcessorAsync(nn::irsensor::IrCameraHandle, nn::applet::AppletResourceUserId, pid)
        public IrsensorResult StopImageProcessorAsync(
            IrCameraHandle irCameraHandle,
            AppletResourceUserId appletResourceUserId,
            [ClientProcessId] ulong pid)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, irCameraHandle });

            return IrsensorResult.Success;
        }

        [CmifCommand(319)] // 4.0.0+
        // ActivateIrsensorWithFunctionLevel(nn::applet::AppletResourceUserId, nn::irsensor::PackedFunctionLevel, pid)
        public IrsensorResult ActivateIrsensorWithFunctionLevel(
            AppletResourceUserId appletResourceUserId,
            PackedFunctionLevel packedFunctionLevel,
            [ClientProcessId] ulong pid)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceIrs, new { appletResourceUserId, packedFunctionLevel });

            return IrsensorResult.Success;
        }

        private IrsensorResult CheckCameraHandle(IrCameraHandle irCameraHandle)
        {
            if (irCameraHandle.DeviceType == 1 || (PlayerIndex)irCameraHandle.PlayerNumber >= PlayerIndex.Unknown)
            {
                return IrsensorResult.InvalidCameraHandle;
            }

            return IrsensorResult.Success;
        }
    }
}
