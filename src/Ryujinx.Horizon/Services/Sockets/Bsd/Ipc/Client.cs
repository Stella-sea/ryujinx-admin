using Ryujinx.Common;
using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.SupervisorCall;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Socket;
using Ryujinx.Horizon.Sdk.Socket.Impl;
using Ryujinx.Horizon.Sdk.Socket.Sf;
using Ryujinx.Horizon.Sdk.Socket.Types;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Ryujinx.Horizon.Services.Sockets.Bsd.Ipc
{
    partial class Client : IClient, IDisposable
    {
        private static readonly List<IPollManager> _pollManagers =
        [
            EventFileDescriptorPollManager.Instance,
            ManagedSocketPollManager.Instance
        ];

        private BsdContext _context;
        private readonly bool _isPrivileged;

        public Client(BsdServicePermissionLevel permissionLevel)
        {
            _isPrivileged = permissionLevel == BsdServicePermissionLevel.System;
        }

        private BsdResult ConfirmBsdResult(ref int result, LinuxError errorCode)
        {
            if (errorCode != LinuxError.SUCCESS)
            {
                if (errorCode != LinuxError.EWOULDBLOCK)
                {
                    Logger.Warning?.Print(LogClass.ServiceBsd, $"Operation failed with error {errorCode}.");
                }

                result = -1;
            }

            return BsdResult.Success;
        }

        private static AddressFamily ConvertBsdAddressFamily(BsdAddressFamily family)
        {
            return family switch
            {
                BsdAddressFamily.Unspecified => AddressFamily.Unspecified,
                BsdAddressFamily.InterNetwork => AddressFamily.InterNetwork,
                BsdAddressFamily.InterNetworkV6 => AddressFamily.InterNetworkV6,
                BsdAddressFamily.Unknown => AddressFamily.Unknown,
                _ => throw new NotImplementedException(family.ToString()),
            };
        }

        private LinuxError SetResultErrno(IFileDescriptor socket, int result)
        {
            return result == 0 && !socket.Blocking ? LinuxError.EWOULDBLOCK : LinuxError.SUCCESS;
        }

        private BsdResult SocketInternal(
            BsdAddressFamily domain,
            BsdSocketType type,
            ProtocolType protocol,
            bool exempt,
            out int result,
            out LinuxError bsdErrno)
        {
            Logger.Info?.PrintMsg(LogClass.ServiceBsd, $"Creating socket with domain={domain}, type={type}, protocol={protocol}");

            BsdSocketCreationFlags creationFlags = (BsdSocketCreationFlags)((int)type >> (int)BsdSocketCreationFlags.FlagsShift);
            type &= BsdSocketType.TypeMask;

            if (domain == BsdAddressFamily.Unknown)
            {
                result = -1;
                bsdErrno = LinuxError.EPROTONOSUPPORT;
                return ConfirmBsdResult(ref result, bsdErrno);
            }
            else if ((type == BsdSocketType.Seqpacket || type == BsdSocketType.Raw) && !_isPrivileged)
            {
                if (domain != BsdAddressFamily.InterNetwork || type != BsdSocketType.Raw || protocol != ProtocolType.Icmp)
                {
                    result = -1;
                    bsdErrno = LinuxError.EPROTONOSUPPORT;
                    return ConfirmBsdResult(ref result, bsdErrno);
                }
            }

            AddressFamily netDomain = ConvertBsdAddressFamily(domain);

            if (protocol == ProtocolType.IP)
            {
                if (type == BsdSocketType.Stream)
                {
                    protocol = ProtocolType.Tcp;
                }
                else if (type == BsdSocketType.Dgram)
                {
                    protocol = ProtocolType.Udp;
                }
            }

            bsdErrno = LinuxError.SUCCESS;
            ManagedSocket newBsdSocket;

            try
            {
                newBsdSocket = new ManagedSocket(netDomain, (SocketType)type, protocol, Device.Current.System.Config.MultiplayerLanInterfaceId)
                {
                    Blocking = !creationFlags.HasFlag(BsdSocketCreationFlags.NonBlocking),
                };
            }
            catch (SocketException exception)
            {
                result = 0;
                bsdErrno = WinSockHelper.ConvertError((WsaError)exception.ErrorCode);
                return ConfirmBsdResult(ref result, bsdErrno);
            }

            result = _context.RegisterFileDescriptor(newBsdSocket);

            if (result == -1)
            {
                bsdErrno = LinuxError.EBADF;
            }

            if (exempt)
            {
                Logger.Info?.Print(LogClass.ServiceBsd, "Disconnecting exempt socket.");
                newBsdSocket.Disconnect();
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        private void WriteSockAddr(out BsdSockAddr buffer, ISocket socket, bool isRemote)
        {
            IPEndPoint endPoint = isRemote ? socket.RemoteEndPoint : socket.LocalEndPoint;

            if (endPoint != null)
            {
                buffer = BsdSockAddr.FromIPEndPoint(endPoint);
            }
            else
            {
                buffer = new BsdSockAddr();
            }
        }

        [CmifCommand(0)]
        // Initialize(nn::socket::BsdBufferConfig config, u64 pid, u64 transferMemorySize, KObject<copy, transfer_memory>, pid) -> u32 bsd_errno
        public BsdResult RegisterClient(
            LibraryConfigData data, 
            [ClientProcessId] ulong pid, 
            ulong transferMemorySize, 
            [CopyHandle] int handle,
            out LinuxError bsdErrno)
        {
            _context = BsdContext.GetOrRegister(pid);

            /*
            typedef struct  {
                u32 version;                // Observed 1 on 2.0 LibAppletWeb, 2 on 3.0.
                u32 tcp_tx_buf_size;        // Size of the TCP transfer (send) buffer (initial or fixed).
                u32 tcp_rx_buf_size;        // Size of the TCP recieve buffer (initial or fixed).
                u32 tcp_tx_buf_max_size;    // Maximum size of the TCP transfer (send) buffer. If it is 0, the size of the buffer is fixed to its initial value.
                u32 tcp_rx_buf_max_size;    // Maximum size of the TCP receive buffer. If it is 0, the size of the buffer is fixed to its initial value.
                u32 udp_tx_buf_size;        // Size of the UDP transfer (send) buffer (typically 0x2400 bytes).
                u32 udp_rx_buf_size;        // Size of the UDP receive buffer (typically 0xA500 bytes).
                u32 sb_efficiency;          // Number of buffers for each socket (standard values range from 1 to 8).
            } BsdBufferConfig;
            */

            // bsd_error
            bsdErrno = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceBsd);

            // Close transfer memory immediately as we don't use it.
            Syscall.CloseHandle(handle);

            return BsdResult.Success;
        }

        [CmifCommand(1)]
        // StartMonitoring(u64, pid)
        public BsdResult StartMonitoring([ClientProcessId] ulong pid, ulong pidReserved)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceBsd, new { pidReserved });

            return BsdResult.Success;
        }

        [CmifCommand(2)]
        // Socket(u32 domain, u32 type, u32 protocol) -> (i32 ret, u32 bsd_errno)
        public BsdResult Socket(
            BsdAddressFamily domain, 
            BsdSocketType type, 
            ProtocolType protocol, 
            out int result, 
            out LinuxError bsdErrno)
        {
            return SocketInternal(domain, type, protocol, false, out result, out bsdErrno);
        }

        [CmifCommand(3)]
        // SocketExempt(u32 domain, u32 type, u32 protocol) -> (i32 ret, u32 bsd_errno)
        public BsdResult SocketExempt(
            BsdAddressFamily domain, 
            BsdSocketType type, 
            ProtocolType protocol, 
            out int result, 
            out LinuxError bsdErrno)
        {
            return SocketInternal(domain, type, protocol, true, out result, out bsdErrno);
        }

        [CmifCommand(4)]
        // Open(u32 flags, array<unknown, 0x21> path) -> (i32 ret, u32 bsd_errno)
        public BsdResult Open(
            uint flags, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> pathBuffer, 
            out int result, 
            out LinuxError bsdErrno)
        {
            string path = Encoding.ASCII.GetString(pathBuffer);

            result = -1;
            bsdErrno = LinuxError.EOPNOTSUPP;
            ConfirmBsdResult(ref result, LinuxError.EOPNOTSUPP);

            Logger.Stub?.PrintStub(LogClass.ServiceBsd, new { path, flags });

            return BsdResult.Success;
        }

        [CmifCommand(5)]
        // Select(u32 nfds, nn::socket::timeval timeout, buffer<nn::socket::fd_set, 0x21, 0> readfds_in, buffer<nn::socket::fd_set, 0x21, 0> writefds_in, buffer<nn::socket::fd_set, 0x21, 0> errorfds_in)
        // -> (i32 ret, u32 bsd_errno, buffer<nn::socket::fd_set, 0x22, 0> readfds_out, buffer<nn::socket::fd_set, 0x22, 0> writefds_out, buffer<nn::socket::fd_set, 0x22, 0> errorfds_out)
        public BsdResult Select(
            int fdsCount, 
            int timeout, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> readFdsIn, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> writeFdsIn, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> errorFdsIn,
            out int result,
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> readFdsOut, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> writeFdsOut, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> errorFdsOut)
        {
            List<IFileDescriptor> readFds = _context.RetrieveFileDescriptorsFromMask(readFdsIn);
            List<IFileDescriptor> writeFds = _context.RetrieveFileDescriptorsFromMask(writeFdsIn);
            List<IFileDescriptor> errorFds = _context.RetrieveFileDescriptorsFromMask(errorFdsIn);
            
            int actualFdsCount = readFds.Count + writeFds.Count + errorFds.Count;

            if (fdsCount == 0 || actualFdsCount == 0)
            {
                result = 0;
                bsdErrno = LinuxError.SUCCESS;
                ConfirmBsdResult(ref result, bsdErrno);

                return BsdResult.Success;
            }

            PollEvent[] events = new PollEvent[actualFdsCount];

            int index = 0;

            foreach (IFileDescriptor fd in readFds)
            {
                events[index] = new PollEvent(new PollEventData { InputEvents = PollEventTypeMask.Input }, fd);

                index++;
            }

            foreach (IFileDescriptor fd in writeFds)
            {
                events[index] = new PollEvent(new PollEventData { InputEvents = PollEventTypeMask.Output }, fd);

                index++;
            }

            foreach (IFileDescriptor fd in errorFds)
            {
                events[index] = new PollEvent(new PollEventData { InputEvents = PollEventTypeMask.Error }, fd);

                index++;
            }

            List<PollEvent>[] eventsByPollManager = new List<PollEvent>[_pollManagers.Count];

            for (int i = 0; i < eventsByPollManager.Length; i++)
            {
                eventsByPollManager[i] = [];

                foreach (PollEvent evnt in events)
                {
                    if (_pollManagers[i].IsCompatible(evnt))
                    {
                        eventsByPollManager[i].Add(evnt);
                    }
                }
            }

            int updatedCount = 0;

            for (int i = 0; i < _pollManagers.Count; i++)
            {
                if (eventsByPollManager[i].Count > 0)
                {
                    _pollManagers[i].Select(eventsByPollManager[i], timeout, out int updatedPollCount);
                    updatedCount += updatedPollCount;
                }
            }

            readFds.Clear();
            writeFds.Clear();
            errorFds.Clear();

            foreach (PollEvent pollEvent in events)
            {
                for (int i = 0; i < _pollManagers.Count; i++)
                {
                    if (eventsByPollManager[i].Contains(pollEvent))
                    {
                        if (pollEvent.Data.OutputEvents.HasFlag(PollEventTypeMask.Input))
                        {
                            readFds.Add(pollEvent.FileDescriptor);
                        }

                        if (pollEvent.Data.OutputEvents.HasFlag(PollEventTypeMask.Output))
                        {
                            writeFds.Add(pollEvent.FileDescriptor);
                        }

                        if (pollEvent.Data.OutputEvents.HasFlag(PollEventTypeMask.Error))
                        {
                            errorFds.Add(pollEvent.FileDescriptor);
                        }
                    }
                }
            }

            _context.BuildMask(readFds, readFdsOut);
            _context.BuildMask(writeFds, writeFdsOut);
            _context.BuildMask(errorFds, errorFdsOut);

            result = updatedCount;
            bsdErrno = LinuxError.SUCCESS;
            ConfirmBsdResult(ref result, bsdErrno);

            return BsdResult.Success;
        }

        [CmifCommand(6)]
        // Poll(u32 nfds, u32 timeout, buffer<unknown, 0x21, 0> fds) -> (i32 ret, u32 bsd_errno, buffer<unknown, 0x22, 0>)
        public BsdResult Poll(
            int fdsCount,
            int timeout,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<PollEventData> dataIn,
            out int result,
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<PollEventData> dataOut)
        {
            if (timeout < -1 || fdsCount < 0 || fdsCount > dataIn.Length)
            {
                result = -1;
                bsdErrno = LinuxError.EINVAL;
                return ConfirmBsdResult(ref result, bsdErrno);
            }

            PollEvent[] pEvents = new PollEvent[fdsCount];

            for (int i = 0; i < fdsCount; i++)
            {
                PollEventData pollEventData = dataIn[i];

                IFileDescriptor fileDescriptor = _context.RetrieveFileDescriptor(pollEventData.SocketFd);

                if (fileDescriptor == null)
                {
                    result = -1;
                    bsdErrno = LinuxError.EBADF;
                    return ConfirmBsdResult(ref result, bsdErrno);
                }

                pEvents[i] = new PollEvent(pollEventData, fileDescriptor);
            }

            List<PollEvent> discoveredEvents = [];
            List<PollEvent>[] eventsByPollManager = new List<PollEvent>[_pollManagers.Count];

            for (int i = 0; i < eventsByPollManager.Length; i++)
            {
                eventsByPollManager[i] = [];

                foreach (PollEvent pEvent in pEvents)
                {
                    if (_pollManagers[i].IsCompatible(pEvent))
                    {
                        eventsByPollManager[i].Add(pEvent);
                        discoveredEvents.Add(pEvent);
                    }
                }
            }

            foreach (PollEvent pEvent in pEvents)
            {
                if (!discoveredEvents.Contains(pEvent))
                {
                    Logger.Error?.Print(LogClass.ServiceBsd, $"Poll operation is not supported for {pEvent.FileDescriptor.GetType().Name}!");

                    result = -1;
                    bsdErrno = LinuxError.EBADF;
                    return ConfirmBsdResult(ref result, bsdErrno);
                }
            }

            result = 0;
            bsdErrno = LinuxError.SUCCESS;

            if (fdsCount != 0)
            {
                static bool IsUnexpectedLinuxError(LinuxError error)
                {
                    return error is not LinuxError.SUCCESS and not LinuxError.ETIMEDOUT;
                }

                // Hybrid approach
                long budgetLeftMilliseconds;

                if (timeout == -1)
                {
                    budgetLeftMilliseconds = PerformanceCounter.ElapsedMilliseconds + uint.MaxValue;
                }
                else
                {
                    budgetLeftMilliseconds = PerformanceCounter.ElapsedMilliseconds + timeout;
                }

                do
                {
                    for (int i = 0; i < eventsByPollManager.Length; i++)
                    {
                        if (eventsByPollManager[i].Count == 0)
                        {
                            continue;
                        }

                        bsdErrno = _pollManagers[i].Poll(eventsByPollManager[i], 0, out result);

                        if (IsUnexpectedLinuxError(bsdErrno))
                        {
                            break;
                        }

                        if (result > 0)
                        {
                            break;
                        }
                    }

                    if (result > 0)
                    {
                        break;
                    }

                    // If we are here, that mean nothing was available, sleep for 50ms
                    Syscall.SleepThread(50 * 1000000);
                    Horizon.CurrentThread.HandlePostSyscall();
                }
                while (Horizon.CurrentThread.Context.Running && PerformanceCounter.ElapsedMilliseconds < budgetLeftMilliseconds);
            }
            else if (timeout == -1)
            {
                // FIXME: If we get a timeout of -1 and there is no fds to wait on, this should kill the KProcess. (need to check that with re)
                throw new InvalidOperationException();
            }
            else
            {
                Syscall.SleepThread(timeout);
            }

            // TODO: Spanify
            for (int i = 0; i < fdsCount; i++)
            {
                dataOut[i] = pEvents[i].Data;
            }

            // In case of non blocking call timeout should not be returned.
            if (timeout == 0 && bsdErrno == LinuxError.ETIMEDOUT)
            {
                bsdErrno = LinuxError.SUCCESS;
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(7)]
        // Sysctl(buffer<unknown, 0x21, 0>, buffer<unknown, 0x21, 0>) -> (i32 ret, u32 bsd_errno, u32, buffer<unknown, 0x22, 0>)
        public BsdResult Sysctl(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknown0,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknown1,
            out int result,
            out LinuxError bsdErrno,
            out uint unknow3,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> unknown4)
        {
            result = -1;
            bsdErrno = LinuxError.EOPNOTSUPP;
            unknow3 = 0;
            ConfirmBsdResult(ref result, bsdErrno);

            Logger.Stub?.PrintStub(LogClass.ServiceBsd);

            return BsdResult.Success;
        }

        [CmifCommand(8)]
        // Recv(u32 socket, u32 flags) -> (i32 ret, u32 bsd_errno, array<i8, 0x22> message)
        public BsdResult Recv(
            int socketFd, 
            BsdSocketFlags socketFlags, 
            out int result, 
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> message)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.Receive(out result, message, socketFlags);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = SetResultErrno(socket, result);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(9)]
        // RecvFrom(u32 sock, u32 flags) -> (i32 ret, u32 bsd_errno, u32 addrlen, buffer<i8, 0x22, 0> message, buffer<nn::socket::sockaddr_in, 0x22, 0x10>)
        public BsdResult RecvFrom(
            int socketFd,
            BsdSocketFlags socketFlags,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> message,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            addrLen = 0;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.ReceiveFrom(out result, message, message.Length, socketFlags, out IPEndPoint endPoint);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = SetResultErrno(socket, result);

                    if (sockAddr.Length > 0)
                    {
                        sockAddr[0] = BsdSockAddr.FromIPEndPoint(endPoint);
                        addrLen = 0x10;
                    }
                    else
                    {
                        bsdErrno = LinuxError.ENOMEM;
                    }
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(10)]
        // Send(u32 socket, u32 flags, buffer<i8, 0x21, 0>) -> (i32 ret, u32 bsd_errno)
        public BsdResult Send(
            int socketFd,
            BsdSocketFlags socketFlags,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> message,
            out int result,
            out LinuxError bsdErrno)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.Send(out result, message, socketFlags);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = SetResultErrno(socket, result);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(11)]
        // SendTo(u32 socket, u32 flags, buffer<i8, 0x21, 0>, buffer<nn::socket::sockaddr_in, 0x21, 0x10>) -> (i32 ret, u32 bsd_errno)
        public BsdResult SendTo(
            int socketFd,
            BsdSocketFlags socketFlags,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> message,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                IPEndPoint endPoint = sockAddr[0].ToIPEndPoint();

                bsdErrno = socket.SendTo(out result, message, message.Length, socketFlags, endPoint);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = SetResultErrno(socket, result);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(12)]
        // Accept(u32 socket) -> (i32 ret, u32 bsd_errno, u32 addrlen, buffer<nn::socket::sockaddr_in, 0x22, 0x10> addr)
        public BsdResult Accept(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out int addrLen,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            addrLen = 0;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.Accept(out ISocket newSocket);

                if (newSocket == null && bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = LinuxError.EWOULDBLOCK;
                }
                else if (bsdErrno == LinuxError.SUCCESS)
                {
                    result = _context.RegisterFileDescriptor(newSocket);

                    if (result == -1)
                    {
                        bsdErrno = LinuxError.EBADF;
                    }
                    else
                    {
                        WriteSockAddr(out sockAddr[0], newSocket, true);
                    }

                    ConfirmBsdResult(ref result, bsdErrno);

                    addrLen = 0x10;

                    return BsdResult.Success;
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(13)]
        // Bind(u32 socket, buffer<nn::socket::sockaddr_in, 0x21, 0x10> addr) -> (i32 ret, u32 bsd_errno)
        public BsdResult Bind(
            int socketFd,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                IPEndPoint endPoint = sockAddr[0].ToIPEndPoint();

                bsdErrno = socket.Bind(endPoint);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(14)]
        // Connect(u32 socket, buffer<nn::socket::sockaddr_in, 0x21, 0x10>) -> (i32 ret, u32 bsd_errno)
        public BsdResult Connect(
            int socketFd,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                IPEndPoint endPoint = sockAddr[0].ToIPEndPoint();

                bsdErrno = socket.Connect(endPoint);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(15)]
        // GetPeerName(u32 socket) -> (i32 ret, u32 bsd_errno, u32 addrlen, buffer<nn::socket::sockaddr_in, 0x22, 0x10> addr)
        public BsdResult GetPeerName(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            addrLen = 0;
            ISocket socket = _context.RetrieveSocket(socketFd);
            if (socket != null)
            {
                bsdErrno = LinuxError.ENOTCONN;

                if (socket.RemoteEndPoint != null)
                {
                    bsdErrno = LinuxError.SUCCESS;

                    WriteSockAddr(out sockAddr[0], socket, true);
                    ConfirmBsdResult(ref result, bsdErrno);
                    addrLen = 0x10;
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(16)]
        // GetSockName(u32 socket) -> (i32 ret, u32 bsd_errno, u32 addrlen, buffer<nn::socket::sockaddr_in, 0x22, 0x10> addr)
        public BsdResult GetSockName(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<BsdSockAddr> sockAddr)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            addrLen = 0;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = LinuxError.SUCCESS;

                WriteSockAddr(out sockAddr[0], socket, false);
                ConfirmBsdResult(ref result, bsdErrno);
                addrLen = 0x10;
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(17)]
        // GetSockOpt(u32 socket, u32 level, u32 option_name) -> (i32 ret, u32 bsd_errno, u32, buffer<unknown, 0x22, 0>)
        public BsdResult GetSockOpt(
            int socketFd,
            SocketOptionLevel level,
            BsdSocketOption option,
            out int result,
            out LinuxError bsdErrno,
            out uint unknown,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> optionValue)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            unknown = 0;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.GetSocketOption(option, level, optionValue);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(18)]
        // Listen(u32 socket, u32 backlog) -> (i32 ret, u32 bsd_errno)
        public BsdResult Listen(int socketFd, int backlog, out int result, out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.Listen(backlog);
            }
            else
            {
                Logger.Warning?.PrintMsg(LogClass.ServiceBsd, $"Invalid socket fd '{socketFd}'.");
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(19)]
        // Ioctl(u32 fd, u32 request, u32 bufcount, buffer<unknown, 0x21, 0>, buffer<unknown, 0x21, 0>, buffer<unknown, 0x21, 0>, buffer<unknown, 0x21, 0>) -> (i32 ret, u32 bsd_errno, buffer<unknown, 0x22, 0>, buffer<unknown, 0x22, 0>, buffer<unknown, 0x22, 0>, buffer<unknown, 0x22, 0>)
        public BsdResult Ioctl(
            int socketFd,
            BsdIoctl cmd,
            int bufferCount,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknownIn0,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknownIn1,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknownIn2,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> unknownIn3,
            out int result,
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> unknownOut0,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> unknownOut1,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> unknownOut2,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> unknownOut3)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                switch (cmd)
                {
                    case BsdIoctl.AtMark:
                        bsdErrno = LinuxError.SUCCESS;

                        // FIXME: OOB not implemented.
                        unknownOut0[0] = 0;
                        break;

                    default:
                        bsdErrno = LinuxError.EOPNOTSUPP;

                        Logger.Warning?.Print(LogClass.ServiceBsd, $"Unsupported Ioctl Cmd: {cmd}");
                        break;
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(20)]
        // Fcntl(u32 socket, u32 cmd, u32 arg) -> (i32 ret, u32 bsd_errno)
        public BsdResult Fcntl(
            int socketFd,
            int cmd,
            int arg, 
            out int result,
            out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = LinuxError.SUCCESS;

                // F_GETFL
                if (cmd == 0x3)
                {
                    result = !socket.Blocking ? 0x800 : 0;
                }
                // F_SETFL
                else if (cmd == 0x4)
                {
                    socket.Blocking = (arg & 0x800) == 0;
                    result = 0;
                }
                else
                {
                    bsdErrno = LinuxError.EOPNOTSUPP;
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(21)]
        // SetSockOpt(u32 socket, u32 level, u32 option_name, buffer<unknown, 0x21, 0> option_value) -> (i32 ret, u32 bsd_errno)
        public BsdResult SetSockOpt(
            int socketFd,
            SocketOptionLevel level,
            BsdSocketOption option,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> optionValue,
            out int result,
            out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = socket.SetSocketOption(option, level, optionValue);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(22)]
        // Shutdown(u32 socket, u32 how) -> (i32 ret, u32 bsd_errno)
        public BsdResult Shutdown(int socketFd, BsdSocketShutdownFlags how, out int result, out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = LinuxError.EINVAL;

                if (how is >= BsdSocketShutdownFlags.Receive and <= BsdSocketShutdownFlags.ReceiveAndSend)
                {
                    bsdErrno = socket.Shutdown(how);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(23)]
        // ShutdownAllSockets(u32 how) -> (i32 ret, u32 bsd_errno)
        public BsdResult ShutdownAllSockets(BsdSocketShutdownFlags how, out int result, out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EINVAL;

            if (how is >= BsdSocketShutdownFlags.Receive and <= BsdSocketShutdownFlags.ReceiveAndSend)
            {
                bsdErrno = _context.ShutdownAllSockets((BsdSocketShutdownFlags)how);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(24)]
        // Write(u32 fd, buffer<i8, 0x21, 0> message) -> (i32 ret, u32 bsd_errno)
        public BsdResult Write(
            int socketFd,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> message, 
            out int result, 
            out LinuxError bsdErrno)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            IFileDescriptor file = _context.RetrieveFileDescriptor(socketFd);

            if (file != null)
            {
                bsdErrno = file.Write(out result, message);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    SetResultErrno(file, result);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(25)]
        // Read(u32 fd) -> (i32 ret, u32 bsd_errno, buffer<i8, 0x22, 0> message)
        public BsdResult Read(
            int socketFd, 
            out int result, 
            out LinuxError bsdErrno, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> message)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            IFileDescriptor file = _context.RetrieveFileDescriptor(socketFd);

            if (file != null)
            {
                bsdErrno = file.Read(out result, message);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    SetResultErrno(file, result);
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(26)]
        // Close(u32 fd) -> (i32 ret, u32 bsd_errno)
        public BsdResult Close(int socketFd, out int result, out LinuxError bsdErrno)
        {
            result = 0;
            bsdErrno = LinuxError.EBADF;

            if (_context.CloseFileDescriptor(socketFd))
            {
                bsdErrno = LinuxError.SUCCESS;
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(27)]
        // DuplicateSocket(u32 fd, u64 reserved) -> (i32 ret, u32 bsd_errno)
        public BsdResult DuplicateSocket(int socketFd, ulong reserved, out int result, out LinuxError bsdErrno)
        {
            result = -1;
            bsdErrno = LinuxError.ENOENT;

            if (_isPrivileged)
            {
                bsdErrno = LinuxError.SUCCESS;

                result = _context.DuplicateFileDescriptor(socketFd);

                if (result == -1)
                {
                    bsdErrno = LinuxError.EBADF;
                }
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(29)] // 7.0.0+
        // RecvMMsg(u32 fd, u32 vlen, u32 flags, u32 reserved, nn::socket::TimeVal timeout) -> (i32 ret, u32 bsd_errno, buffer<bytes, 6> message);
        public BsdResult RecvMMsg(
            int socketFd,
            int vLen,
            BsdSocketFlags socketFlags,
            uint reserved,
            TimeVal timeout,
            out int result,
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> message)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = BsdMMsgHdr.Deserialize(out BsdMMsgHdr bsdMessage, message, vLen);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = socket.RecvMMsg(out result, bsdMessage, socketFlags, timeout);

                    if (bsdErrno == LinuxError.SUCCESS)
                    {
                        bsdErrno = BsdMMsgHdr.Serialize(message, bsdMessage);
                    }
                }
            }

            if (bsdErrno == LinuxError.SUCCESS)
            {
                SetResultErrno(socket, result);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(30)] // 7.0.0+
        // SendMMsg(u32 fd, u32 vlen, u32 flags) -> (i32 ret, u32 bsd_errno, buffer<bytes, 6> message);
        public BsdResult SendMMsg(
            int socketFd,
            int vLen,
            BsdSocketFlags socketFlags,
            out int result,
            out LinuxError bsdErrno,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> message)
        {
            result = -1;
            bsdErrno = LinuxError.EBADF;
            ISocket socket = _context.RetrieveSocket(socketFd);

            if (socket != null)
            {
                bsdErrno = BsdMMsgHdr.Deserialize(out BsdMMsgHdr bsdMessage, message, vLen);

                if (bsdErrno == LinuxError.SUCCESS)
                {
                    bsdErrno = socket.SendMMsg(out result, bsdMessage, socketFlags);

                    if (bsdErrno == LinuxError.SUCCESS)
                    {
                        bsdErrno = BsdMMsgHdr.Serialize(message, bsdMessage);
                    }
                }
            }

            if (bsdErrno == LinuxError.SUCCESS)
            {
                SetResultErrno(socket, result);
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }

        [CmifCommand(31)] // 7.0.0+
        // EventFd(nn::socket::EventFdFlags flags, u64 initval) -> (i32 ret, u32 bsd_errno)
        public BsdResult EventFd(EventFdFlags flags, ulong initialVal, out int result, out LinuxError bsdErrno)
        {
            EventFileDescriptor newEventFile = new(initialVal, flags);

            bsdErrno = LinuxError.SUCCESS;

            result = _context.RegisterFileDescriptor(newEventFile);

            if (result == -1)
            {
                bsdErrno = LinuxError.EBADF;
            }

            return ConfirmBsdResult(ref result, bsdErrno);
        }


        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
