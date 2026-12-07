using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Socket.Types;
using System;
using System.Net.Sockets;

namespace Ryujinx.Horizon.Sdk.Socket.Sf
{
    interface IClient : IServiceObject
    {
        public BsdResult RegisterClient(
            LibraryConfigData data, 
            ulong pid, 
            ulong transferMemorySize, 
            int handle,
            out LinuxError bsdErrno);

        public BsdResult StartMonitoring(ulong pid, ulong pidReserved);
        public BsdResult Socket(
            BsdAddressFamily domain, 
            BsdSocketType type, 
            ProtocolType protocol, 
            out int result, 
            out LinuxError bsdErrno);
        
        public BsdResult SocketExempt(
            BsdAddressFamily domain, 
            BsdSocketType type, 
            ProtocolType protocol, 
            out int result, 
            out LinuxError bsdErrno);
        public BsdResult Open(uint flags, Span<byte> pathBuffer, out int result, out LinuxError bsdErrno);

        public BsdResult Select(
            int fdsCount, 
            int timeout, 
            Span<byte> readFdsIn, 
            Span<byte> writeFdsIn, 
            Span<byte> errorFdsIn,
            out int result,
            out LinuxError bsdErrno,
            Span<byte> readFdsOut, 
            Span<byte> writeFdsOut, 
            Span<byte> errorFdsOut);

        public BsdResult Poll(
            int fdsCount,
            int timeout,
            Span<PollEventData> dataIn,
            out int result,
            out LinuxError bsdErrno,
            Span<PollEventData> dataOut);

        public BsdResult Sysctl(
            Span<byte> unknown0,
            Span<byte> unknown1,
            out int result,
            out LinuxError bsdErrno,
            out uint unknow3,
            Span<byte> unknown4);

        public BsdResult Recv(
            int socketFd, 
            BsdSocketFlags socketFlags, 
            out int result, 
            out LinuxError bsdErrno,
            Span<byte> message);

        public BsdResult RecvFrom(
            int socketFd,
            BsdSocketFlags socketFlags,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            Span<byte> message,
            Span<BsdSockAddr> sockAddr);

        public BsdResult Send(
            int socketFd,
            BsdSocketFlags socketFlags,
            Span<byte> message,
            out int result,
            out LinuxError bsdErrno);

        public BsdResult SendTo(
            int socketFd,
            BsdSocketFlags socketFlags,
            Span<byte> message,
            Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno);

        public BsdResult Accept(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out int addrLen,
            Span<BsdSockAddr> sockAddr);

        public BsdResult Bind(
            int socketFd,
            Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno);

        public BsdResult Connect(
            int socketFd,
            Span<BsdSockAddr> sockAddr,
            out int result,
            out LinuxError bsdErrno);

        public BsdResult GetPeerName(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            Span<BsdSockAddr> sockAddr);

        public BsdResult GetSockName(
            int socketFd,
            out int result,
            out LinuxError bsdErrno,
            out uint addrLen,
            Span<BsdSockAddr> sockAddr);

        public BsdResult GetSockOpt(
            int socketFd,
            SocketOptionLevel level,
            BsdSocketOption option,
            out int result,
            out LinuxError bsdErrno,
            out uint unknown,
            Span<byte> optionValue);

        public BsdResult Listen(int socketFd, int backlog, out int result, out LinuxError bsdErrno);
        public BsdResult Ioctl(
            int socketFd,
            BsdIoctl cmd,
            int bufferCount,
            Span<byte> unknownIn0,
            Span<byte> unknownIn1,
            Span<byte> unknownIn2,
            Span<byte> unknownIn3,
            out int result,
            out LinuxError bsdErrno,
            Span<byte> unknownOut0,
            Span<byte> unknownOut1,
            Span<byte> unknownOut2,
            Span<byte> unknownOut3);

        public BsdResult Fcntl(
            int socketFd,
            int cmd,
            int arg, 
            out int result,
            out LinuxError bsdErrno);

        public BsdResult SetSockOpt(
            int socketFd,
            SocketOptionLevel level,
            BsdSocketOption option,
            Span<byte> optionValue,
            out int result,
            out LinuxError bsdErrno);

        public BsdResult Shutdown(int socketFd, BsdSocketShutdownFlags how, out int result, out LinuxError bsdErrno);
        public BsdResult ShutdownAllSockets(BsdSocketShutdownFlags how, out int result, out LinuxError bsdErrno);
        public BsdResult Write(int socketFd, Span<byte> message, out int result, out LinuxError bsdErrno);
        public BsdResult Read(int socketFd, out int result, out LinuxError bsdErrno, Span<byte> message);
        public BsdResult Close(int socketFd, out int result, out LinuxError bsdErrno);
        public BsdResult DuplicateSocket(int socketFd, ulong reserved, out int result, out LinuxError bsdErrno);
        public BsdResult RecvMMsg(
            int socketFd,
            int vLen,
            BsdSocketFlags socketFlags,
            uint reserved,
            TimeVal timeout,
            out int result,
            out LinuxError bsdErrno,
            Span<byte> message);

        public BsdResult SendMMsg(
            int socketFd,
            int vLen,
            BsdSocketFlags socketFlags,
            out int result,
            out LinuxError bsdErrno,
            Span<byte> message);

        public BsdResult EventFd(EventFdFlags flags, ulong initialVal, out int result, out LinuxError bsdErrno);
    }
}
