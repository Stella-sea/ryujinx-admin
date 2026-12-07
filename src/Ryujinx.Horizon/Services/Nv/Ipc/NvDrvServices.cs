using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Nvdrv;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostAsGpu;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostChannel;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrl;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostCtrlGpu;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostDbgGpu;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvHostProfGpu;
using Ryujinx.Horizon.Sdk.Nvdrv.Impl.NvMap;
using Ryujinx.Horizon.Sdk.Nvdrv.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Memory;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Ryujinx.Horizon.Services.Nv.Ipc
{
    partial class NvDrvServices : INvDrvServices
    {
        private static readonly List<string> _deviceFileDebugRegistry =
        [
            "/dev/nvhost-dbg-gpu",
            "/dev/nvhost-prof-gpu"
        ];

        private static readonly Dictionary<string, Type> _deviceFileRegistry = new()
        {
            { "/dev/nvmap",           typeof(NvMapDeviceFile)         },
            { "/dev/nvhost-ctrl",     typeof(NvHostCtrlDeviceFile)    },
            { "/dev/nvhost-ctrl-gpu", typeof(NvHostCtrlGpuDeviceFile) },
            { "/dev/nvhost-as-gpu",   typeof(NvHostAsGpuDeviceFile)   },
            { "/dev/nvhost-gpu",      typeof(NvHostGpuDeviceFile)     },
            //{ "/dev/nvhost-msenc",    typeof(NvHostChannelDeviceFile) },
            { "/dev/nvhost-nvdec",    typeof(NvHostChannelDeviceFile) },
            //{ "/dev/nvhost-nvjpg",    typeof(NvHostChannelDeviceFile) },
            { "/dev/nvhost-vic",      typeof(NvHostChannelDeviceFile) },
            //{ "/dev/nvhost-display",  typeof(NvHostChannelDeviceFile) },
            { "/dev/nvhost-dbg-gpu",  typeof(NvHostDbgGpuDeviceFile)  },
            { "/dev/nvhost-prof-gpu", typeof(NvHostProfGpuDeviceFile) },
        };

        private IVirtualMemoryManager _clientMemory;
        private ulong _owner;
        private readonly uint _permissions;

        private bool _transferMemInitialized = false;

        // TODO: This should call set:sys::GetDebugModeFlag
        private readonly bool _debugModeEnabled = false;

        public NvDrvServices(uint permissions)
        {
            _owner = 0;
            _permissions = permissions;
        }

        private NvInnerResult Open(string path, out int fd)
        {
            fd = -1;

            if (!_debugModeEnabled && _deviceFileDebugRegistry.Contains(path))
            {
                return NvInnerResult.NotSupported;
            }

            if (_deviceFileRegistry.TryGetValue(path, out Type deviceFileClass))
            {
                ConstructorInfo constructor = deviceFileClass.GetConstructor([typeof(IVirtualMemoryManager), typeof(ulong)
                ]);

                NvDeviceFile deviceFile = (NvDeviceFile)constructor.Invoke([_clientMemory, _owner]);

                deviceFile.Path = path;

                fd = NvService.DeviceFileIdRegistry.Add(deviceFile);

                return NvInnerResult.Success;
            }

            Logger.Warning?.Print(LogClass.ServiceNv, $"Cannot find file device \"{path}\"!");

            return NvInnerResult.FileOperationFailed;
        }

        private NvInnerResult GetDeviceFileFromFd(int fd, out NvDeviceFile deviceFile)
        {
            deviceFile = null;

            if (fd < 0)
            {
                return NvInnerResult.InvalidParameter;
            }

            deviceFile = NvService.DeviceFileIdRegistry.GetData<NvDeviceFile>(fd);

            if (deviceFile == null)
            {
                Logger.Warning?.Print(LogClass.ServiceNv, $"Invalid file descriptor {fd}");

                return NvInnerResult.NotImplemented;
            }

            if (deviceFile.Owner != _owner)
            {
                return NvInnerResult.AccessDenied;
            }

            return NvInnerResult.Success;
        }

        private NvInnerResult EnsureInitialized()
        {
            if (_owner == 0)
            {
                Logger.Warning?.Print(LogClass.ServiceNv, "INvDrvServices is not initialized!");

                return NvInnerResult.NotInitialized;
            }

            return NvInnerResult.Success;
        }

        private NvInnerResult ConvertInternalErrorCode(NvInternalResult errorCode)
        {
            return errorCode switch
            {
                NvInternalResult.Success => NvInnerResult.Success,
                NvInternalResult.Unknown0x72 => NvInnerResult.AlreadyAllocated,
                NvInternalResult.TimedOut or NvInternalResult.TryAgain or NvInternalResult.Interrupted => NvInnerResult.Timeout,
                NvInternalResult.InvalidAddress => NvInnerResult.InvalidAddress,
                NvInternalResult.NotSupported or NvInternalResult.Unknown0x18 => NvInnerResult.NotSupported,
                NvInternalResult.InvalidState => NvInnerResult.InvalidState,
                NvInternalResult.ReadOnlyAttribute => NvInnerResult.ReadOnlyAttribute,
                NvInternalResult.NoSpaceLeft or NvInternalResult.FileTooBig => NvInnerResult.InvalidSize,
                NvInternalResult.FileTableOverflow or NvInternalResult.BadFileNumber => NvInnerResult.FileOperationFailed,
                NvInternalResult.InvalidInput => NvInnerResult.InvalidValue,
                NvInternalResult.NotADirectory => NvInnerResult.DirectoryOperationFailed,
                NvInternalResult.Busy => NvInnerResult.Busy,
                NvInternalResult.BadAddress => NvInnerResult.InvalidAddress,
                NvInternalResult.AccessDenied or NvInternalResult.OperationNotPermitted => NvInnerResult.AccessDenied,
                NvInternalResult.OutOfMemory => NvInnerResult.InsufficientMemory,
                NvInternalResult.DeviceNotFound => NvInnerResult.ModuleNotPresent,
                NvInternalResult.IoError => NvInnerResult.ResourceError,
                _ => NvInnerResult.IoctlFailed,
            };
        }

        [CmifCommand(0)]
        // Open(buffer<bytes, 5> path) -> (s32 fd, u32 error_code)
        public NvResult Open([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> path, out int fd, out NvInnerResult error)
        {
            error = EnsureInitialized();
            fd = -1;

            if (error == NvInnerResult.Success)
            {
                error = Open(StringUtils.ReadAsciiString(path, out int _), out fd);
            }

            return NvResult.Success;
        }

        [CmifCommand(1)]
        // Ioctl(s32 fd, u32 ioctl_cmd, buffer<bytes, 0x21> in_args) -> (u32 error_code, buffer<bytes, 0x22> out_args)
        public NvResult Ioctl(
            int fd,
            NvIoctl ioctlCommand,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> inArgs,
            out NvInnerResult error,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> outArgs)
        {
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    NvInternalResult internalResult = deviceFile.Ioctl(ioctlCommand, 
                        (ioctlCommand.DirectionValue & NvIoctl.Direction.Read) == NvIoctl.Direction.Read ? inArgs : outArgs);

                    if (internalResult == NvInternalResult.NotImplemented)
                    {
                        throw new NvIoctlNotImplementedException(deviceFile, ioctlCommand);
                    }

                    error = ConvertInternalErrorCode(internalResult);

                    if ((ioctlCommand.DirectionValue & NvIoctl.Direction.ReadWrite) == NvIoctl.Direction.ReadWrite)
                    {
                        inArgs.CopyTo(outArgs);
                    }
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(2)]
        // Close(s32 fd) -> u32 error_code
        public NvResult Close(int fd, out NvInnerResult error)
        {
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    deviceFile.Close();

                    NvService.DeviceFileIdRegistry.Delete(fd);
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(3)]
        // Initialize(u32 transfer_memory_size, handle<copy, process> current_process, handle<copy, transfer_memory> transfer_memory) -> u32 error_code
        public NvResult Initialize(
            uint transferMemSize,
            [CopyHandle] int clientHandle,
            [CopyHandle] int transferMemHandle,
            out NvInnerResult error)
        {
            // TODO: When transfer memory will be implemented, this could be removed.
            _transferMemInitialized = true;

            _clientMemory = Horizon.GetCurrentProcess().HandleTable.GetKProcess(clientHandle).CpuMemory;

            Syscall.GetProcessId(out _owner, clientHandle);

            error = NvInnerResult.Success;

            // Close the process and transfer memory handles immediately as we don't use them.
            Syscall.CloseHandle(clientHandle);
            Syscall.CloseHandle(transferMemHandle);

            return NvResult.Success;
        }

        [CmifCommand(4)]
        // QueryEvent(s32 fd, u32 event_id) -> (u32, handle<copy, event>)
        public NvResult QueryEvent(int fd, uint eventId, out NvInnerResult error, [CopyHandle] out int eventHandle)
        {
            eventHandle = 0;
            
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    NvInternalResult internalResult = deviceFile.QueryEvent(out eventHandle, eventId);

                    if (internalResult == NvInternalResult.NotImplemented)
                    {
                        throw new NvQueryEventNotImplementedException(deviceFile, eventId);
                    }

                    error = ConvertInternalErrorCode(internalResult);
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(5)]
        // MapSharedMemory(s32 fd, u32 argument, handle<copy, shared_memory>) -> u32 error_code
        public NvResult MapSharedMemory(int fd, uint argument, [CopyHandle] int sharedMemHandle, out NvInnerResult error)
        {
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    error = ConvertInternalErrorCode(deviceFile.MapSharedMemory(sharedMemHandle, argument));
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(6)]
        // GetStatus() -> (unknown<0x20>, u32 error_code)
        public NvResult GetStatus(out NvStatus nvStatus, out NvInnerResult error)
        {
            error = NvInnerResult.NotInitialized;
            nvStatus = default;
            
            // TODO: When transfer memory will be implemented, check if it's mapped instead.
            if (_transferMemInitialized)
            {
                // TODO: Populate values when more RE will be done.
                nvStatus = new()
                {
                    MemoryValue1 = 0, // GetMemStats(transfer_memory + 0x60, 3)
                    MemoryValue2 = 0, // GetMemStats(transfer_memory + 0x60, 5)
                    MemoryValue3 = 0, // transfer_memory + 0x78
                    MemoryValue4 = 0, // transfer_memory + 0x80
                };
                
                error = NvInnerResult.Success;

                Logger.Stub?.PrintStub(LogClass.ServiceNv);
            }

            return NvResult.Success;
        }

        [CmifCommand(7)]
        // ForceSetClientPid(AppletResourceUserId aruid) -> u32 error_code
        public NvResult SetAruidWithoutCheck(AppletResourceUserId aruid, out NvInnerResult error)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(8)]
        // SetClientPID(u64, pid) -> u32 error_code
        public NvResult SetAruid(AppletResourceUserId aruid, [ClientProcessId] ulong pid, out NvInnerResult error)
        {
            error = NvInnerResult.Success;
            
            Logger.Stub?.PrintStub(LogClass.ServiceNv);

            return NvResult.Success;
        }

        [CmifCommand(9)]
        // DumpGraphicsMemoryInfo()
        public NvResult DumpGraphicsMemoryInfo()
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNv);

            return NvResult.Success;
        }

        [CmifCommand(10)] // 3.0.0+
        // InitializeDevtools(u32, handle<copy>) -> u32 error_code;
        public NvResult InitializeDevtools(uint size, [CopyHandle] int transferMemHandle, out NvInnerResult error)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(11)] // 3.0.0+
        // Ioctl2(s32 fd, u32 ioctl_cmd, buffer<bytes, 0x21> in_args, buffer<bytes, 0x21> inline_in_buffer) -> (u32 error_code, buffer<bytes, 0x22> out_args)
        public NvResult Ioctl2(
            int fd,
            NvIoctl ioctlCommand,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> inArgs,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> buffer,
            out NvInnerResult error,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> outArgs)
        {
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    NvInternalResult internalResult = deviceFile.Ioctl2(ioctlCommand, 
                        (ioctlCommand.DirectionValue & NvIoctl.Direction.Read) == NvIoctl.Direction.Read ? inArgs : outArgs, buffer);
                        
                    if (internalResult == NvInternalResult.NotImplemented)
                    {
                        throw new NvIoctlNotImplementedException(deviceFile, ioctlCommand);
                    }

                    error = ConvertInternalErrorCode(internalResult);
                        
                    if ((ioctlCommand.DirectionValue & NvIoctl.Direction.ReadWrite) == NvIoctl.Direction.ReadWrite)
                    {
                        inArgs.CopyTo(outArgs);
                    }
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(12)] // 3.0.0+
        // Ioctl3(s32 fd, u32 ioctl_cmd, buffer<bytes, 0x21> in_args) -> (u32 error_code, buffer<bytes, 0x22> out_args,  buffer<bytes, 0x22> inline_out_buffer)
        public NvResult Ioctl3(
            int fd,
            NvIoctl ioctlCommand,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> inArgs,
            out NvInnerResult error,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> outArgs,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> buffer)
        {
            error = EnsureInitialized();

            if (error == NvInnerResult.Success)
            {
                error = GetDeviceFileFromFd(fd, out NvDeviceFile deviceFile);

                if (error == NvInnerResult.Success)
                {
                    NvInternalResult internalResult = deviceFile.Ioctl3(ioctlCommand, 
                        (ioctlCommand.DirectionValue & NvIoctl.Direction.Read) == NvIoctl.Direction.Read ? inArgs : outArgs, buffer);

                    if (internalResult == NvInternalResult.NotImplemented)
                    {
                        throw new NvIoctlNotImplementedException(deviceFile, ioctlCommand);
                    }

                    error = ConvertInternalErrorCode(internalResult);

                    if ((ioctlCommand.DirectionValue & NvIoctl.Direction.ReadWrite) == NvIoctl.Direction.ReadWrite)
                    {
                        inArgs.CopyTo(outArgs);
                    }
                }
            }

            return NvResult.Success;
        }

        [CmifCommand(13)] // 3.0.0+
        // FinishInitialize(unknown<8>)
        public NvResult SetGraphicsFirmwareMemoryMarginEnabled(ulong unknown)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceNv);

            return NvResult.Success;
        }
    }
}
