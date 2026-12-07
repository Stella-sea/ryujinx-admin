using Ryujinx.Common;
using Ryujinx.Horizon.Kernel.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Kernel.Process;
using Ryujinx.Horizon.Kernel.Threading;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Kernel.Ipc
{
    public sealed class KServerSession : KSynchronizationObject
    {
        private static readonly MemoryState[] _ipcMemoryStates =
        [
            MemoryState.IpcBuffer3,
            MemoryState.IpcBuffer0,
            MemoryState.IpcBuffer1,
            (MemoryState)0xfffce5d4 //This is invalid, shouldn't be accessed.
        ];

        private readonly struct Message
        {
            public ulong Address { get; }
            public ulong Size { get; }
            public bool IsCustom { get; }

            public Message(KThread thread, ulong customCmdBuffAddress, ulong customCmdBuffSize)
            {
                IsCustom = customCmdBuffAddress != 0;

                if (IsCustom)
                {
                    Address = customCmdBuffAddress;
                    Size = customCmdBuffSize;
                }
                else
                {
                    Address = thread.TlsAddress;
                    Size = 0x100;
                }
            }

            public Message(KSessionRequest request) : this(
                request.ClientThread,
                request.CustomCmdBuffAddr,
                request.CustomCmdBuffSize)
            { }
        }
        
        private readonly KSession _parent;

        private readonly LinkedList<KSessionRequest> _requests;

        private KSessionRequest _activeRequest;

        public KServerSession(KSession parent)
        {
            _parent = parent;

            _requests = [];
        }

        public Result OnRequest(KSessionRequest request)
        {
            if (_parent.IsServerClosed())
            {
                return KernelResult.PortRemoteClosed;
            }
            
            if (Horizon.CurrentThread.TerminationRequested)
            {
                return KernelResult.ThreadTerminating;
            }

            if (request.AsyncEvent == null)
            {
                Horizon.CurrentThread.Reschedule(ThreadSchedState.Waiting);
            }

            _requests.AddLast(request);

            if (_requests.Count == 1)
            {
                NotifyAvailable();
            }

            return Result.Success;
        }

        public Result Receive(ulong customCmdBuffAddr = 0, ulong customCmdBuffSize = 0)
        {
            KThread serverThread = Horizon.CurrentThread;
            KProcess serverProcess = Horizon.GetCurrentProcess();

            KCriticalSection.Enter();

            if (_parent.IsClientClosed())
            {
                KCriticalSection.Leave();

                return KernelResult.PortRemoteClosed;
            }

            if (_activeRequest != null || !DequeueRequest(out KSessionRequest request))
            {
                KCriticalSection.Leave();

                return KernelResult.NotFound;
            }

            if (request.ClientThread == null)
            {
                KCriticalSection.Leave();

                return KernelResult.PortRemoteClosed;
            }

            KThread clientThread = request.ClientThread;
            KProcess clientProcess = clientThread.Owner;

            KCriticalSection.Leave();

            _activeRequest = request;

            request.ServerProcess = serverProcess;

            Message clientMsg = new(request);
            Message serverMsg = new(serverThread, customCmdBuffAddr, customCmdBuffSize);
            
            Header clientHeader = clientProcess.CpuMemory.Read<Header>(clientMsg.Address);
            Header serverHeader = serverProcess.CpuMemory.Read<Header>(serverMsg.Address);
            
            SpecialHeader clientSpecialHeader =  
                clientHeader.HasSpecialHeader ? clientProcess.CpuMemory.Read<SpecialHeader>(clientMsg.Address + 8) : default;
            
            SpecialHeader serverSpecialHeader =  
                serverHeader.HasSpecialHeader ? serverProcess.CpuMemory.Read<SpecialHeader>(serverMsg.Address + 8) : default;
            
            int clientMessageSize = GetMessageSize(clientHeader, clientSpecialHeader);
            
            int serverMessageSize = GetMessageSize(serverHeader, serverSpecialHeader);
            
            if (clientHeader.ReceiveListOffset == 0)
            {
                clientHeader.ReceiveListOffset = clientMessageSize;
            }

            if (serverHeader.ReceiveListOffset == 0)
            {
                serverHeader.ReceiveListOffset = serverMessageSize;
            }
            
            Result serverResult = KernelResult.NotFound;
            Result clientResult = Result.Success;

            void CleanUpForError()
            {
                if (request.BufferDescriptorTable.UnmapServerBuffers(serverProcess.MemoryManager) == Result.Success)
                {
                    request.BufferDescriptorTable.RestoreClientBuffers(clientProcess.MemoryManager);
                }
                
                CloseAllHandles(serverMsg, clientHeader, clientSpecialHeader, serverProcess);

                KCriticalSection.Enter();

                _activeRequest = null;

                if (_requests.Count != 0)
                {
                    NotifyAvailable();
                }

                KCriticalSection.Leave();

                WakeClientThread(request, clientResult);
                
                KSessionRequest.RequestPool.Release(request);
            }
            
            if (clientHeader.ReceiveStaticMode < 2 &&
                (ulong)clientHeader.ReceiveListOffset * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            else if (clientHeader.ReceiveStaticMode == 2 &&
                     (ulong)clientHeader.ReceiveListOffset * 4 + 8 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            else if (clientHeader.ReceiveStaticMode > 2 &&
                     (ulong)clientHeader.ReceiveStaticMode * 8 - 0x10 + (ulong)clientHeader.ReceiveListOffset * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }

            if (clientHeader.ReceiveListOffset < clientMessageSize)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            
            if ((ulong)clientMessageSize * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.CmdBufferTooSmall;
            }

            HipcReceiveListEntry[] receiveList = GetReceiveList(
                serverProcess,
                serverMsg,
                serverHeader.ReceiveStaticMode,
                serverHeader.ReceiveListOffset * 4);
            
            serverProcess.CpuMemory.Write(serverMsg.Address + 0, clientHeader);
            
            uint offset = 2;

            // Copy handles.
            if (clientHeader.HasSpecialHeader)
            {
                if (clientSpecialHeader.MoveHandlesCount != 0)
                {
                    CleanUpForError();

                    return KernelResult.InvalidCombination;
                }
                
                serverProcess.CpuMemory.Write(serverMsg.Address + offset * 4, clientSpecialHeader);
                
                offset++;
                
                if (clientSpecialHeader.SendPid)
                {
                    serverProcess.CpuMemory.Write(serverMsg.Address + offset * 4, clientProcess.Pid);

                    offset += 2;
                }
                
                for (int index = 0; index < clientSpecialHeader.CopyHandlesCount; index++)
                {
                    int newHandle = 0;
                    int handle = clientProcess.CpuMemory.Read<int>(clientMsg.Address + offset * 4);

                    if (clientResult == Result.Success && handle != 0)
                    {
                        clientResult = GetCopyObjectHandle(clientThread, serverProcess, handle, out newHandle);
                    }

                    serverProcess.CpuMemory.Write(serverMsg.Address + offset * 4, newHandle);

                    offset++;
                }
                
                for (int index = 0; index < clientSpecialHeader.MoveHandlesCount; index++)
                {
                    int newHandle = 0;
                    int handle = clientProcess.CpuMemory.Read<int>(clientMsg.Address + offset * 4);

                    if (handle != 0)
                    {
                        if (clientResult == Result.Success)
                        {
                            clientResult = GetMoveObjectHandle(clientProcess, serverProcess, handle, out newHandle);
                        }
                        else
                        {
                            clientProcess.HandleTable.CloseHandle(handle);
                        }
                    }

                    serverProcess.CpuMemory.Write(serverMsg.Address + offset * 4, newHandle);

                    offset++;
                }

                if (clientResult != Result.Success)
                {
                    CleanUpForError();

                    return serverResult;
                }
            }

            // Copy pointer/receive list buffers.
            uint recvListDstOffset = 0;
            
            for (int index = 0; index < clientHeader.SendStaticsCount; index++)
            {
                HipcStaticDescriptor descriptor = clientProcess.CpuMemory.Read<HipcStaticDescriptor>(clientMsg.Address + offset * 4);
                
                if (descriptor.Size != 0)
                {
                    clientResult = GetReceiveListAddress(
                        descriptor,
                        serverMsg,
                        serverHeader.ReceiveStaticMode,
                        clientMessageSize,
                        receiveList,
                        ref recvListDstOffset,
                        out ulong recvListBufferAddress);

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }

                    clientResult = clientProcess.MemoryManager.CopyDataToCurrentProcess(
                        recvListBufferAddress,
                        descriptor.Size,
                        descriptor.Address,
                        MemoryState.IsPoolAllocated,
                        MemoryState.IsPoolAllocated,
                        KMemoryPermission.Read,
                        MemoryAttribute.Uncached,
                        MemoryAttribute.None);

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }
                    
                    descriptor = new HipcStaticDescriptor(recvListBufferAddress, descriptor.Size, descriptor.ReceiveIndex);
                }
                else
                {
                    descriptor = new HipcStaticDescriptor(0, descriptor.Size, descriptor.ReceiveIndex);
                }
                
                serverProcess.CpuMemory.Write(serverMsg.Address + offset * 4, descriptor);

                offset += 2;
            }

            // Copy send, receive and exchange buffers.
            int totalBuffersCount =
                clientHeader.SendBuffersCount +
                clientHeader.ReceiveBuffersCount +
                clientHeader.ExchangeBuffersCount;

            for (int index = 0; index < totalBuffersCount; index++)
            {
                ulong clientDescAddress = clientMsg.Address + offset * 4;

                uint descWord0 = clientProcess.CpuMemory.Read<uint>(clientDescAddress + 0);
                uint descWord1 = clientProcess.CpuMemory.Read<uint>(clientDescAddress + 4);
                uint descWord2 = clientProcess.CpuMemory.Read<uint>(clientDescAddress + 8);

                bool isSendDesc = index < clientHeader.SendBuffersCount;
                bool isExchangeDesc = index >= clientHeader.SendBuffersCount + clientHeader.ReceiveBuffersCount;

                bool notReceiveDesc = isSendDesc || isExchangeDesc;
                bool isReceiveDesc = !notReceiveDesc;

                KMemoryPermission permission = index >= clientHeader.SendBuffersCount
                    ? KMemoryPermission.ReadAndWrite
                    : KMemoryPermission.Read;

                uint sizeHigh4 = (descWord2 >> 24) & 0xf;

                ulong bufferSize = descWord0 | (ulong)sizeHigh4 << 32;

                ulong dstAddress = 0;

                if (bufferSize != 0)
                {
                    ulong bufferAddress = descWord2 >> 28;
                    bufferAddress |= ((descWord2 >> 2) & 7) << 4;

                    bufferAddress = (bufferAddress << 32) | descWord1;

                    MemoryState state = _ipcMemoryStates[(descWord2 + 1) & 3];

                    clientResult = serverProcess.MemoryManager.MapBufferFromClientProcess(
                        bufferSize,
                        bufferAddress,
                        clientProcess.MemoryManager,
                        permission,
                        state,
                        notReceiveDesc,
                        out dstAddress);

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }

                    if (isSendDesc)
                    {
                        clientResult = request.BufferDescriptorTable.AddSendBuffer(bufferAddress, dstAddress, bufferSize, state);
                    }
                    else if (isReceiveDesc)
                    {
                        clientResult = request.BufferDescriptorTable.AddReceiveBuffer(bufferAddress, dstAddress, bufferSize, state);
                    }
                    else /* if (isExchangeDesc) */
                    {
                        clientResult = request.BufferDescriptorTable.AddExchangeBuffer(bufferAddress, dstAddress, bufferSize, state);
                    }

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }
                }

                descWord1 = (uint)dstAddress;

                descWord2 &= 3;

                descWord2 |= sizeHigh4 << 24;

                descWord2 |= (uint)(dstAddress >> 34) & 0x3ffffffc;
                descWord2 |= (uint)(dstAddress >> 4) & 0xf0000000;

                ulong serverDescAddress = serverMsg.Address + offset * 4;

                serverProcess.CpuMemory.Write(serverDescAddress + 0, descWord0);
                serverProcess.CpuMemory.Write(serverDescAddress + 4, descWord1);
                serverProcess.CpuMemory.Write(serverDescAddress + 8, descWord2);

                offset += 3;
            }

            // Copy raw data.
            if (clientHeader.DataWordsCount != 0)
            {
                ulong copySrc = clientMsg.Address + offset * 4;
                ulong copyDst = serverMsg.Address + offset * 4;
                
                ulong copySize = (ulong)clientHeader.DataWordsCount * 4;

                if (serverMsg.IsCustom || clientMsg.IsCustom)
                {
                    KMemoryPermission permission = clientMsg.IsCustom
                        ? KMemoryPermission.None
                        : KMemoryPermission.Read;

                    clientResult = clientProcess.MemoryManager.CopyDataToCurrentProcess(
                        copyDst,
                        copySize,
                        copySrc,
                        MemoryState.IsPoolAllocated,
                        MemoryState.IsPoolAllocated,
                        permission,
                        MemoryAttribute.Uncached,
                        MemoryAttribute.None);
                }
                else
                {
                    serverProcess.CpuMemory.Write(copyDst, clientProcess.CpuMemory.GetReadOnlySequence(copySrc, (int)copySize));
                }

                if (clientResult != Result.Success)
                {
                    CleanUpForError();

                    return serverResult;
                }
            }

            return Result.Success;
        }

        public Result Reply(ulong customCmdBuffAddr = 0, ulong customCmdBuffSize = 0)
        {
            KThread serverThread = Horizon.CurrentThread;
            KProcess serverProcess = Horizon.GetCurrentProcess();

            KCriticalSection.Enter();

            if (_activeRequest == null)
            {
                KCriticalSection.Leave();

                return KernelResult.InvalidState;
            }

            KSessionRequest request = _activeRequest;

            _activeRequest = null;

            if (_requests.Count != 0)
            {
                NotifyAvailable();
            }

            KCriticalSection.Leave();

            KThread clientThread = request.ClientThread;
            KProcess clientProcess = clientThread.Owner;

            Message clientMsg = new(request);
            Message serverMsg = new(serverThread, customCmdBuffAddr, customCmdBuffSize);
            
            Header clientHeader = clientProcess.CpuMemory.Read<Header>(clientMsg.Address);
            Header serverHeader = serverProcess.CpuMemory.Read<Header>(serverMsg.Address);
            
            SpecialHeader clientSpecialHeader =  
                clientHeader.HasSpecialHeader ? clientProcess.CpuMemory.Read<SpecialHeader>(clientMsg.Address + 8) : default;
            
            SpecialHeader serverSpecialHeader =  
                serverHeader.HasSpecialHeader ? serverProcess.CpuMemory.Read<SpecialHeader>(serverMsg.Address + 8) : default;

            int clientMessageSize = GetMessageSize(clientHeader, clientSpecialHeader);
            
            int serverMessageSize = GetMessageSize(serverHeader, serverSpecialHeader);
            
            if (clientHeader.ReceiveListOffset == 0)
            {
                clientHeader.ReceiveListOffset = clientMessageSize;
            }
            
            Result clientResult = Result.Success;
            Result serverResult = Result.Success;

            void CleanUpForError()
            {
                CloseAllHandles(clientMsg, serverHeader, serverSpecialHeader, clientProcess);

                FinishRequest(request, clientResult);
                
                KSessionRequest.RequestPool.Release(request);
            }
            
            if (clientHeader.ReceiveStaticMode < 2 &&
                (ulong)clientHeader.ReceiveListOffset * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            else if (clientHeader.ReceiveStaticMode == 2 &&
                     (ulong)clientHeader.ReceiveListOffset * 4 + 8 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            else if (clientHeader.ReceiveStaticMode > 2 &&
                     (ulong)clientHeader.ReceiveStaticMode * 8 - 0x10 + (ulong)clientHeader.ReceiveListOffset * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            
            if (clientHeader.ReceiveListOffset < clientMessageSize)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }
            
            if ((uint)serverMessageSize * 4 > clientMsg.Size)
            {
                CleanUpForError();

                return KernelResult.CmdBufferTooSmall;
            }

            if (serverHeader.SendBuffersCount != 0 ||
                serverHeader.ReceiveBuffersCount != 0 ||
                serverHeader.ExchangeBuffersCount != 0)
            {
                CleanUpForError();

                return KernelResult.InvalidCombination;
            }

            // Read receive list.
            HipcReceiveListEntry[] receiveList = GetReceiveList(
                clientProcess,
                clientMsg,
                clientHeader.ReceiveStaticMode,
                clientHeader.ReceiveListOffset * 4);

            // Copy receive and exchange buffers.
            clientResult = request.BufferDescriptorTable.CopyBuffersToClient(clientProcess.MemoryManager);

            if (clientResult != Result.Success)
            {
                CleanUpForError();

                return serverResult;
            }

            // Copy header.
            clientProcess.CpuMemory.Write(clientMsg.Address + 0, serverHeader);

            // Copy handles.
            uint offset = 2;
            
            if (serverHeader.HasSpecialHeader)
            {
                clientProcess.CpuMemory.Write(clientMsg.Address + offset * 4, serverSpecialHeader);
                
                offset++;
                
                if (serverSpecialHeader.SendPid)
                {
                    clientProcess.CpuMemory.Write(clientMsg.Address + offset * 4, serverProcess.Pid);

                    offset += 2;
                }
                
                for (int index = 0; index < serverSpecialHeader.CopyHandlesCount; index++)
                {
                    int newHandle = 0;

                    int handle = serverProcess.CpuMemory.Read<int>(serverMsg.Address + offset * 4);

                    if (handle != 0)
                    {
                        GetCopyObjectHandle(serverThread, clientProcess, handle, out newHandle);
                    }

                    clientProcess.CpuMemory.Write(clientMsg.Address + offset * 4, newHandle);

                    offset++;
                }
                
                for (int index = 0; index < serverSpecialHeader.MoveHandlesCount; index++)
                {
                    int newHandle = 0;

                    int handle = serverProcess.CpuMemory.Read<int>(serverMsg.Address + offset * 4);

                    if (handle != 0)
                    {
                        if (clientResult == Result.Success)
                        {
                            clientResult = GetMoveObjectHandle(serverProcess, clientProcess, handle, out newHandle);
                        }
                        else
                        {
                            serverProcess.HandleTable.CloseHandle(handle);
                        }
                    }

                    clientProcess.CpuMemory.Write(clientMsg.Address + offset * 4, newHandle);

                    offset++;
                }
            }

            // Copy pointer/receive list buffers.
            uint recvListDstOffset = 0;
            
            for (int index = 0; index < serverHeader.SendStaticsCount; index++)
            {
                HipcStaticDescriptor descriptor = serverProcess.CpuMemory.Read<HipcStaticDescriptor>(serverMsg.Address + offset * 4);

                ulong recvListBufferAddress = 0;
                
                if (descriptor.Size != 0)
                {
                    clientResult = GetReceiveListAddress(
                        descriptor,
                        clientMsg,
                        clientHeader.ReceiveStaticMode,
                        serverMessageSize,
                        receiveList,
                        ref recvListDstOffset,
                        out recvListBufferAddress);

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }

                    clientResult = clientProcess.MemoryManager.CopyDataFromCurrentProcess(
                        recvListBufferAddress,
                        descriptor.Size,
                        MemoryState.IsPoolAllocated,
                        MemoryState.IsPoolAllocated,
                        KMemoryPermission.Read,
                        MemoryAttribute.Uncached,
                        MemoryAttribute.None,
                        descriptor.Address);

                    if (clientResult != Result.Success)
                    {
                        CleanUpForError();

                        return serverResult;
                    }
                }

                ulong dstDescAddress = clientMsg.Address + offset * 4;
                
                HipcStaticDescriptor clientPointerDesc = new(recvListBufferAddress, descriptor.Size, descriptor.ReceiveIndex);

                clientProcess.CpuMemory.Write(dstDescAddress + 0, clientPointerDesc);

                offset += 2;
            }

            // Set send, receive and exchange buffer descriptors to zero.
            int totalBuffersCount =
                serverHeader.SendBuffersCount +
                serverHeader.ReceiveBuffersCount +
                serverHeader.ExchangeBuffersCount;

            for (int index = 0; index < totalBuffersCount; index++)
            {
                ulong dstDescAddress = clientMsg.Address + offset * 4;

                clientProcess.CpuMemory.Write(dstDescAddress + 0, 0);
                clientProcess.CpuMemory.Write(dstDescAddress + 4, 0);
                clientProcess.CpuMemory.Write(dstDescAddress + 8, 0);

                offset += 3;
            }

            // Copy raw data.
            if (serverHeader.DataWordsCount != 0)
            {
                ulong copyDst = clientMsg.Address + offset * 4;
                ulong copySrc = serverMsg.Address + offset * 4;
                
                ulong copySize = (ulong)serverHeader.DataWordsCount * 4;

                if (serverMsg.IsCustom || clientMsg.IsCustom)
                {
                    KMemoryPermission permission = clientMsg.IsCustom
                        ? KMemoryPermission.None
                        : KMemoryPermission.Read;

                    clientResult = clientProcess.MemoryManager.CopyDataFromCurrentProcess(
                        copyDst,
                        copySize,
                        MemoryState.IsPoolAllocated,
                        MemoryState.IsPoolAllocated,
                        permission,
                        MemoryAttribute.Uncached,
                        MemoryAttribute.None,
                        copySrc);
                }
                else
                {
                    clientProcess.CpuMemory.Write(copyDst, serverProcess.CpuMemory.GetReadOnlySequence(copySrc, (int)copySize));
                }
            }

            // Unmap buffers from server.
            FinishRequest(request, clientResult);
            
            KSessionRequest.RequestPool.Release(request);

            return serverResult;
        }

        private int GetMessageSize(Header header, SpecialHeader specialHeader)
        {
            return header.SendStaticsCount * 2 +
                header.SendBuffersCount * 3 +
                header.ReceiveBuffersCount * 3 +
                header.ExchangeBuffersCount * 3 +
                header.DataWordsCount +
                specialHeader.CopyHandlesCount +
                specialHeader.MoveHandlesCount +
                (header.HasSpecialHeader ? specialHeader.SendPid ? 5 : 3 : 2); // with pid : with special header : base size
        }

        private static Result GetCopyObjectHandle(KThread srcThread, KProcess dstProcess, int srcHandle, out int dstHandle)
        {
            dstHandle = 0;

            KProcess srcProcess = srcThread.Owner;

            KAutoObject obj;

            if (srcHandle == KHandleTable.SelfProcessHandle)
            {
                obj = srcProcess;
            }
            else if (srcHandle == KHandleTable.SelfThreadHandle)
            {
                obj = srcThread;
            }
            else
            {
                obj = srcProcess.HandleTable.GetObject<KAutoObject>(srcHandle);
            }

            if (obj != null)
            {
                return dstProcess.HandleTable.GenerateHandle(obj, out dstHandle);
            }
            else
            {
                return KernelResult.InvalidHandle;
            }
        }

        private static Result GetMoveObjectHandle(KProcess srcProcess, KProcess dstProcess, int srcHandle, out int dstHandle)
        {
            dstHandle = 0;

            KAutoObject obj = srcProcess.HandleTable.GetObject<KAutoObject>(srcHandle);

            if (obj != null)
            {
                Result result = dstProcess.HandleTable.GenerateHandle(obj, out dstHandle);

                srcProcess.HandleTable.CloseHandle(srcHandle);

                return result;
            }
            else
            {
                return KernelResult.InvalidHandle;
            }
        }
        
        private static HipcReceiveListEntry[] GetReceiveList(KProcess ownerProcess, Message message, int recvListType, int recvListOffset)
        {
            int recvListSize = 0;

            if (recvListType >= 3)
            {
                recvListSize = recvListType - 2;
            }
            else if (recvListType == 2)
            {
                recvListSize = 1;
            }

            HipcReceiveListEntry[] receiveList = new HipcReceiveListEntry[recvListSize];
            
            ulong recvListAddress = message.Address + (ulong)recvListOffset;

            for (int index = 0; index < recvListSize; index++)
            {
                receiveList[index] = ownerProcess.CpuMemory.Read<HipcReceiveListEntry>(recvListAddress + (ulong)index * 8);
            }

            return receiveList;
        }

        private static Result GetReceiveListAddress(
            HipcStaticDescriptor descriptor,
            Message message,
            int recvListType,
            int messageSizeInWords,
            HipcReceiveListEntry[] receiveList,
            ref uint dstOffset,
            out ulong address)
        {
            ulong recvListBufferAddress;
            address = 0;

            if (recvListType == 0)
            {
                return KernelResult.OutOfResource;
            }
            else if (recvListType is 1 or 2)
            {
                ulong recvListBaseAddr;
                ulong recvListEndAddr;

                if (recvListType == 1)
                {
                    recvListBaseAddr = message.Address + (uint)messageSizeInWords * 4;
                    recvListEndAddr = message.Address + message.Size;
                }
                else /* if (recvListType == 2) */
                {
                    recvListBaseAddr = receiveList[0].Address;

                    uint size = receiveList[0].Size;

                    if (size == 0)
                    {
                        return KernelResult.OutOfResource;
                    }

                    recvListEndAddr = recvListBaseAddr + size;
                }

                recvListBufferAddress = BitUtils.AlignUp<ulong>(recvListBaseAddr + dstOffset, 0x10);
                
                ulong endAddress = recvListBufferAddress + descriptor.Size;

                dstOffset = (uint)endAddress - (uint)recvListBaseAddr;
                
                if (recvListBufferAddress + descriptor.Size <= recvListBufferAddress ||
                    recvListBufferAddress + descriptor.Size > recvListEndAddr)
                {
                    return KernelResult.OutOfResource;
                }
            }
            else /* if (recvListType > 2) */
            {
                if (descriptor.ReceiveIndex >= receiveList.Length)
                {
                    return KernelResult.OutOfResource;
                }

                recvListBufferAddress = receiveList[descriptor.ReceiveIndex].Address;

                uint size = receiveList[descriptor.ReceiveIndex].Size;
                
                if (recvListBufferAddress == 0 || size == 0 || size < descriptor.Size)
                {
                    return KernelResult.OutOfResource;
                }
            }

            address = recvListBufferAddress;

            return Result.Success;
        }
        
        private static void CloseAllHandles(Message message, Header header, SpecialHeader specialHeader, KProcess process)
        {
            if (header.HasSpecialHeader)
            {
                int totalHandeslCount = specialHeader.CopyHandlesCount + specialHeader.MoveHandlesCount;

                uint offset = 3;
                
                if (specialHeader.SendPid)
                {
                    process.CpuMemory.Write(message.Address + offset * 4, 0L);
                    
                    offset += 2;
                }

                for (int index = 0; index < totalHandeslCount; index++)
                {
                    int handle = process.CpuMemory.Read<int>(message.Address + offset * 4);

                    if (handle != 0)
                    {
                        process.HandleTable.CloseHandle(handle);

                        process.CpuMemory.Write(message.Address + offset * 4, 0);
                    }

                    offset++;
                }
            }
        }

        public override bool IsSignaled()
        {
            if (_parent.IsClientClosed())
            {
                return true;
            }

            return _requests.Count != 0 && _activeRequest == null;
        }

        protected override void Destroy()
        {
            _parent.OnServerClosed();

            CancelAllRequestsServerDisconnected();

            _parent.Close();
        }

        private void CancelAllRequestsServerDisconnected()
        {
            foreach (KSessionRequest request in IterateWithRemovalOfAllRequests())
            {
                FinishRequest(request, KernelResult.PortRemoteClosed);
                
                KSessionRequest.RequestPool.Release(request);
            }
        }

        public void CancelAllRequestsClientDisconnected()
        {
            foreach (KSessionRequest request in IterateWithRemovalOfAllRequests())
            {
                if (request.ClientThread.TerminationRequested)
                {
                    continue;
                }

                // Client sessions can only be disconnected on async requests (because
                // the client would be otherwise blocked waiting for the response), so
                // we only need to handle the async case here.
                if (request.AsyncEvent != null)
                {
                    SendResultToAsyncRequestClient(request, KernelResult.PortRemoteClosed);
                }
                
                KSessionRequest.RequestPool.Release(request);
            }

            WakeServerThreads(KernelResult.PortRemoteClosed);
        }

        private IEnumerable<KSessionRequest> IterateWithRemovalOfAllRequests()
        {
            KCriticalSection.Enter();

            if (_activeRequest != null)
            {
                KSessionRequest request = _activeRequest;

                _activeRequest = null;

                KCriticalSection.Leave();

                yield return request;
            }
            else
            {
                KCriticalSection.Leave();
            }

            while (DequeueRequest(out KSessionRequest request))
            {
                yield return request;
            }
        }

        private bool DequeueRequest(out KSessionRequest request)
        {
            request = null;

            KCriticalSection.Enter();

            bool hasRequest = _requests.First != null;

            if (hasRequest)
            {
                request = _requests.First.Value;

                _requests.RemoveFirst();
            }

            KCriticalSection.Leave();

            return hasRequest;
        }

        private void FinishRequest(KSessionRequest request, Result result)
        {
            KProcess clientProcess = request.ClientThread.Owner;
            KProcess serverProcess = request.ServerProcess;

            Result unmapResult = Result.Success;

            if (serverProcess != null)
            {
                unmapResult = request.BufferDescriptorTable.UnmapServerBuffers(serverProcess.MemoryManager);
            }

            if (unmapResult == Result.Success)
            {
                request.BufferDescriptorTable.RestoreClientBuffers(clientProcess.MemoryManager);
            }

            WakeClientThread(request, result);
        }

        private void WakeClientThread(KSessionRequest request, Result result)
        {
            // Wait client thread waiting for a response for the given request.
            if (request.AsyncEvent != null)
            {
                SendResultToAsyncRequestClient(request, result);
            }
            else
            {
                KCriticalSection.Enter();

                WakeAndSetResult(request.ClientThread, result);

                KCriticalSection.Leave();
            }
        }

        private static void SendResultToAsyncRequestClient(KSessionRequest request, Result result)
        {
            KProcess clientProcess = request.ClientThread.Owner;

            if (result != Result.Success)
            {
                ulong address = request.CustomCmdBuffAddr;

                clientProcess.CpuMemory.Write<ulong>(address, 0);
                clientProcess.CpuMemory.Write(address + 8, result);
            }

            clientProcess.MemoryManager.UnborrowIpcBuffer(request.CustomCmdBuffAddr, request.CustomCmdBuffSize);

            request.AsyncEvent.Signal();
        }

        private void WakeServerThreads(Result result)
        {
            // Wake all server threads waiting for requests.
            KCriticalSection.Enter();

            foreach (KThread thread in WaitingThreads)
            {
                WakeAndSetResult(thread, result, this);
            }

            KCriticalSection.Leave();
        }

        private static void WakeAndSetResult(KThread thread, Result result, KSynchronizationObject signaledObj = null)
        {
            if ((thread.SchedFlags & ThreadSchedState.LowMask) == ThreadSchedState.Waiting)
            {
                thread.SignaledObj = signaledObj;
                thread.ObjSyncResult = result;

                thread.Reschedule(ThreadSchedState.Runnable);
            }
        }
    }
}
