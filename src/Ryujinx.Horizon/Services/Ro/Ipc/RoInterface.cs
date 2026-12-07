using LibHac.Tools.FsSystem;
using Ryujinx.Common;
using Ryujinx.Cpu;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Ldr.Types.Executables;
using Ryujinx.Horizon.Sdk.Ro;
using Ryujinx.Horizon.Sdk.Ro.Detail;
using Ryujinx.Horizon.Sdk.Ro.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Memory;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace Ryujinx.Horizon.Services.Ro.Ipc
{
    partial class RoInterface : IRoInterface, IDisposable
    {
        private const int MaxNrr = 0x40;
        private const int MaxNro = 0x40;
        private const int MaxMapRetries = 0x200;
        private const int GuardPagesSize = 0x4000;

        private const uint NrrMagic = 0x3052524E;
        private const uint NroMagic = 0x304F524E;

        private readonly List<NrrInfo> _nrrInfos;
        private readonly List<NroInfo> _nroInfos;

        private KProcess _owner;
        private IVirtualMemoryManager _ownerMm;

        public RoInterface()
        {
            _nrrInfos = [with(MaxNrr)];
            _nroInfos = [with(MaxNro)];
            _owner = null;
            _ownerMm = null;
        }

        private RoResult ParseNrr(out NrrInfo nrrInfo, ulong nrrAddress, ulong nrrSize)
        {
            nrrInfo = null;

            if (nrrSize == 0 || nrrAddress + nrrSize <= nrrAddress || (nrrSize & 0xFFF) != 0)
            {
                return RoResult.InvalidSize;
            }
            else if ((nrrAddress & 0xFFF) != 0)
            {
                return RoResult.InvalidAddress;
            }

            NrrHeader header = _owner.CpuMemory.Read<NrrHeader>(nrrAddress);

            if (header.Magic != NrrMagic)
            {
                return RoResult.InvalidNrr;
            }
            else if (header.Size != nrrSize)
            {
                return RoResult.InvalidSize;
            }

            List<byte[]> hashes = [];

            for (int i = 0; i < header.HashesCount; i++)
            {
                byte[] hash = new byte[0x20];

                _owner.CpuMemory.Read(nrrAddress + header.HashesOffset + (uint)(i * 0x20), hash);

                hashes.Add(hash);
            }

            nrrInfo = new NrrInfo(nrrAddress, header, hashes);

            return RoResult.Success;
        }

        private bool IsNroHashPresent(byte[] nroHash)
        {
            foreach (NrrInfo info in _nrrInfos)
            {
                foreach (byte[] hash in info.Hashes)
                {
                    if (hash.SequenceEqual(nroHash))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsNroLoaded(byte[] nroHash)
        {
            foreach (NroInfo info in _nroInfos)
            {
                if (info.Hash.SequenceEqual(nroHash))
                {
                    return true;
                }
            }

            return false;
        }

        private RoResult ParseNro(out NroInfo res, ulong nroAddress, ulong nroSize, ulong bssAddress, ulong bssSize)
        {
            res = null;

            if (_nroInfos.Count >= MaxNro)
            {
                return RoResult.TooManyNro;
            }
            else if (nroSize == 0 || nroAddress + nroSize <= nroAddress || (nroSize & 0xFFF) != 0)
            {
                return RoResult.InvalidSize;
            }
            else if (bssSize != 0 && bssAddress + bssSize <= bssAddress)
            {
                return RoResult.InvalidSize;
            }
            else if ((nroAddress & 0xFFF) != 0)
            {
                return RoResult.InvalidAddress;
            }

            uint magic = _owner.CpuMemory.Read<uint>(nroAddress + 0x10);
            uint nroFileSize = _owner.CpuMemory.Read<uint>(nroAddress + 0x18);

            if (magic != NroMagic || nroSize != nroFileSize)
            {
                return RoResult.InvalidNro;
            }

            byte[] nroData = new byte[nroSize];

            _owner.CpuMemory.Read(nroAddress, nroData);

            MemoryStream stream = new(nroData);

            byte[] nroHash = SHA256.HashData(stream);

            if (!IsNroHashPresent(nroHash))
            {
                return RoResult.NotRegistered;
            }

            if (IsNroLoaded(nroHash))
            {
                return RoResult.AlreadyLoaded;
            }

            stream.Position = 0;

            NroExecutable nro = new(stream.AsStorage(), nroAddress, bssAddress);

            // Check if everything is page align.
            if ((nro.Text.Length & 0xFFF) != 0 || (nro.Ro.Length & 0xFFF) != 0 ||
                (nro.Data.Length & 0xFFF) != 0 || (nro.BssSize & 0xFFF) != 0)
            {
                return RoResult.InvalidNro;
            }

            // Check if everything is contiguous.
            if (nro.RoOffset != nro.TextOffset + nro.Text.Length ||
                nro.DataOffset != nro.RoOffset + nro.Ro.Length ||
                nroFileSize != nro.DataOffset + nro.Data.Length)
            {
                return RoResult.InvalidNro;
            }

            // Check the bss size match.
            if (nro.BssSize != bssSize)
            {
                return RoResult.InvalidNro;
            }

            uint totalSize = (uint)nro.Text.Length + (uint)nro.Ro.Length + (uint)nro.Data.Length + nro.BssSize;

            // Apply patches
            Device.Current.FileSystem.ModLoader.ApplyNroPatches(nro);

            res = new NroInfo(
                nro,
                nroHash,
                nroAddress,
                nroSize,
                bssAddress,
                bssSize,
                totalSize);

            return RoResult.Success;
        }

        private RoResult MapNro(KProcess process, NroInfo info, out ulong nroMappedAddress)
        {
            KPageTableBase memMgr = process.MemoryManager;

            int retryCount = 0;

            nroMappedAddress = 0;

            while (retryCount++ < MaxMapRetries)
            {
                RoResult result = MapCodeMemoryInProcess(process, info.NroAddress, info.NroSize, out nroMappedAddress);

                if (result != RoResult.Success)
                {
                    return result;
                }

                if (info.BssSize > 0)
                {
                    Result bssMappingResult = memMgr.MapProcessCodeMemory(nroMappedAddress + info.NroSize, info.BssAddress, info.BssSize);

                    if (bssMappingResult == KernelResult.InvalidMemState)
                    {
                        memMgr.UnmapProcessCodeMemory(nroMappedAddress + info.NroSize, info.BssAddress, info.BssSize);
                        memMgr.UnmapProcessCodeMemory(nroMappedAddress, info.NroAddress, info.NroSize);

                        continue;
                    }
                    else if (bssMappingResult != Result.Success)
                    {
                        memMgr.UnmapProcessCodeMemory(nroMappedAddress + info.NroSize, info.BssAddress, info.BssSize);
                        memMgr.UnmapProcessCodeMemory(nroMappedAddress, info.NroAddress, info.NroSize);

                        return (RoResult)bssMappingResult;
                    }
                }

                if (CanAddGuardRegionsInProcess(process, nroMappedAddress, info.TotalSize))
                {
                    return RoResult.Success;
                }
            }

            return RoResult.InsufficientAddressSpace;
        }

        private bool CanAddGuardRegionsInProcess(KProcess process, ulong baseAddress, ulong size)
        {
            KPageTableBase memMgr = process.MemoryManager;

            KMemoryInfo memInfo = memMgr.QueryMemory(baseAddress - 1);

            if (memInfo.State == MemoryState.Unmapped && baseAddress - GuardPagesSize >= memInfo.Address)
            {
                memInfo = memMgr.QueryMemory(baseAddress + size);

                if (memInfo.State == MemoryState.Unmapped)
                {
                    return baseAddress + size + GuardPagesSize <= memInfo.Address + memInfo.Size;
                }
            }

            return false;
        }

        private RoResult MapCodeMemoryInProcess(KProcess process, ulong baseAddress, ulong size, out ulong targetAddress)
        {
            KPageTableBase memMgr = process.MemoryManager;

            targetAddress = 0;

            int retryCount;

            ulong addressSpacePageLimit = (memMgr.GetAddrSpaceSize() - size) >> 12;

            for (retryCount = 0; retryCount < MaxMapRetries; retryCount++)
            {
                while (true)
                {
                    ulong randomOffset = (ulong)(uint)Random.Shared.Next(0, (int)addressSpacePageLimit) << 12;

                    targetAddress = memMgr.GetAddrSpaceBaseAddr() + randomOffset;

                    if (memMgr.InsideAddrSpace(targetAddress, size) && !memMgr.InsideHeapRegion(targetAddress, size) && !memMgr.InsideAliasRegion(targetAddress, size))
                    {
                        break;
                    }
                }

                Result result = memMgr.MapProcessCodeMemory(targetAddress, baseAddress, size);

                if (result == KernelResult.InvalidMemState)
                {
                    continue;
                }
                else if (result != Result.Success)
                {
                    return (RoResult)result;
                }

                if (!CanAddGuardRegionsInProcess(process, targetAddress, size))
                {
                    continue;
                }

                return RoResult.Success;
            }

            if (retryCount == MaxMapRetries)
            {
                return RoResult.InsufficientAddressSpace;
            }

            return RoResult.Success;
        }

        private Result SetNroMemoryPermissions(KProcess process, NroExecutable relocatableObject, ulong baseAddress)
        {
            ulong textStart = baseAddress + relocatableObject.TextOffset;
            ulong roStart = baseAddress + relocatableObject.RoOffset;
            ulong dataStart = baseAddress + relocatableObject.DataOffset;

            ulong bssStart = dataStart + (ulong)relocatableObject.Data.Length;

            ulong bssEnd = BitUtils.AlignUp<ulong>(bssStart + relocatableObject.BssSize, KPageTableBase.PageSize);

            process.CpuMemory.Write(textStart, relocatableObject.Text);
            process.CpuMemory.Write(roStart, relocatableObject.Ro);
            process.CpuMemory.Write(dataStart, relocatableObject.Data);

            MemoryHelper.FillWithZeros(process.CpuMemory, bssStart, (int)(bssEnd - bssStart));

            Result result = process.MemoryManager.SetProcessMemoryPermission(textStart, roStart - textStart, KMemoryPermission.ReadAndExecute);

            if (result != Result.Success)
            {
                return result;
            }

            result = process.MemoryManager.SetProcessMemoryPermission(roStart, dataStart - roStart, KMemoryPermission.Read);

            if (result != Result.Success)
            {
                return result;
            }

            return process.MemoryManager.SetProcessMemoryPermission(dataStart, bssEnd - dataStart, KMemoryPermission.ReadAndWrite);
        }

        private RoResult RemoveNrrInfo(ulong nrrAddress)
        {
            foreach (NrrInfo info in _nrrInfos)
            {
                if (info.NrrAddress == nrrAddress)
                {
                    _nrrInfos.Remove(info);

                    return RoResult.Success;
                }
            }

            return RoResult.NotLoaded;
        }

        private RoResult RemoveNroInfo(ulong nroMappedAddress)
        {
            foreach (NroInfo info in _nroInfos)
            {
                if (info.NroMappedAddress == nroMappedAddress)
                {
                    _nroInfos.Remove(info);

                    return UnmapNroFromInfo(info);
                }
            }

            return RoResult.NotLoaded;
        }

        private RoResult UnmapNroFromInfo(NroInfo info)
        {
            ulong textSize = (ulong)info.Executable.Text.Length;
            ulong roSize = (ulong)info.Executable.Ro.Length;
            ulong dataSize = (ulong)info.Executable.Data.Length;
            ulong bssSize = info.Executable.BssSize;

            Result result = Result.Success;

            if (info.Executable.BssSize != 0)
            {
                result = _owner.MemoryManager.UnmapProcessCodeMemory(
                    info.NroMappedAddress + textSize + roSize + dataSize,
                    info.Executable.BssAddress,
                    bssSize);
            }

            if (result == Result.Success)
            {
                result = _owner.MemoryManager.UnmapProcessCodeMemory(
                    info.NroMappedAddress + textSize + roSize,
                    info.Executable.SourceAddress + textSize + roSize,
                    dataSize);

                if (result == Result.Success)
                {
                    result = _owner.MemoryManager.UnmapProcessCodeMemory(
                        info.NroMappedAddress,
                        info.Executable.SourceAddress,
                        textSize + roSize);
                }
            }

            return (RoResult)result;
        }

        private RoResult IsInitialized(ulong pid)
        {
            if (_owner != null && _owner.Pid == pid)
            {
                return RoResult.Success;
            }

            return RoResult.InvalidProcess;
        }

        [CmifCommand(0)]
        // LoadNro(u64, u64, u64, u64, u64, pid) -> u64
        public RoResult LoadNro(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            ulong nroHeapAddress,
            ulong nroSize,
            ulong bssHeapAddress,
            ulong bssSize,
            out ulong nroMappedAddress)
        {
            RoResult result = IsInitialized(_owner.Pid);

            nroMappedAddress = 0;

            if (result == RoResult.Success)
            {

                result = ParseNro(out NroInfo info, nroHeapAddress, nroSize, bssHeapAddress, bssSize);

                if (result == RoResult.Success)
                {
                    result = MapNro(_owner, info, out nroMappedAddress);

                    if (result == RoResult.Success)
                    {
                        result = (RoResult)SetNroMemoryPermissions(_owner, info.Executable, nroMappedAddress);

                        if (result == RoResult.Success)
                        {
                            info.NroMappedAddress = nroMappedAddress;

                            _nroInfos.Add(info);
                        }
                    }
                }
            }

            return result;
        }

        [CmifCommand(1)]
        // UnloadNro(u64, u64, pid)
        public RoResult UnloadNro(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            ulong nroMappedAddress)
        {
            RoResult result = IsInitialized(_owner.Pid);

            if (result == RoResult.Success)
            {
                if ((nroMappedAddress & 0xFFF) != 0)
                {
                    return RoResult.InvalidAddress;
                }

                result = RemoveNroInfo(nroMappedAddress);
            }

            return result;
        }

        [CmifCommand(2)]
        // LoadNrr(u64, u64, u64, pid)
        public RoResult LoadNrr(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            ulong nrrAddress,
            ulong nrrSize)
        {
            RoResult result = IsInitialized(_owner.Pid);

            if (result == RoResult.Success)
            {
                result = ParseNrr(out NrrInfo info, nrrAddress, nrrSize);

                if (result == RoResult.Success)
                {
                    if (_nrrInfos.Count >= MaxNrr)
                    {
                        result = RoResult.NotLoaded;
                    }
                    else
                    {
                        _nrrInfos.Add(info);
                    }
                }
            }

            return result;
        }

        [CmifCommand(3)]
        // UnloadNrr(u64, u64, pid)
        public RoResult UnloadNrr(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            ulong nrrHeapAddress)
        {
            RoResult result = IsInitialized(_owner.Pid);

            if (result == RoResult.Success)
            {
                if ((nrrHeapAddress & 0xFFF) != 0)
                {
                    return RoResult.InvalidAddress;
                }

                result = RemoveNrrInfo(nrrHeapAddress);
            }

            return result;
        }

        [CmifCommand(4)]
        // Initialize(u64, pid, KObject)
        public RoResult Initialize(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            [CopyHandle] int processHandle)
        {
            if (_owner != null)
            {
                return RoResult.InvalidSession;
            }

            Device.Current.System.Processes.TryGetValue(pid, out _owner);
            _ownerMm = _owner?.CpuMemory;
            Syscall.CloseHandle(processHandle);

            if (_ownerMm is IRefCounted rc)
            {
                rc.IncrementReferenceCount();
            }

            return RoResult.Success;
        }

        [CmifCommand(10)]
        // LoadNrr2(u64, u64, u64, pid)
        public RoResult LoadNrr2(
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            ulong nrrAddress,
            ulong nrrSize,
            [CopyHandle] int processHandle)
        {
            Syscall.CloseHandle(processHandle);

            return LoadNrr(pid, pidPlaceholder, nrrAddress, nrrSize);
        }

        protected virtual void Dispose(bool isDisposing)
        {
            if (isDisposing)
            {
                foreach (NroInfo info in _nroInfos)
                {
                    UnmapNroFromInfo(info);
                }

                _nroInfos.Clear();

                if (_ownerMm is IRefCounted rc)
                {
                    rc.DecrementReferenceCount();
                }
            }
        }

        public void Dispose()
        {
            Dispose(isDisposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
