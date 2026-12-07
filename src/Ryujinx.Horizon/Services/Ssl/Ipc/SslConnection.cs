using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Ssl;
using Ryujinx.Horizon.Sdk.Ssl.Sf;
using Ryujinx.Horizon.Sdk.Ssl.Types;
using Ryujinx.Horizon.Services.Sockets.Bsd;
using System;
using System.Text;

namespace Ryujinx.Horizon.Services.Ssl.Ipc
{
    partial class SslConnection : ISslConnection, IDisposable
    {
        private bool _doNotClockSocket;
        private bool _getServerCertChain;
        private bool _skipDefaultVerify;
        private bool _enableAlpn;

        private readonly SslVersion _sslVersion;
        private IoMode _ioMode;
        private VerifyOption _verifyOption;
        private SessionCacheMode _sessionCacheMode;
        private string _hostName;

        private SslManagedSocketConnection _connection;
        private BsdContext _bsdContext;
        private readonly ulong _processId;

        private byte[] _nextAplnProto;

        public SslConnection(ulong processId, SslVersion sslVersion)
        {
            _processId = processId;
            _sslVersion = sslVersion;
            _ioMode = IoMode.Blocking;
            _sessionCacheMode = SessionCacheMode.None;
            _verifyOption = VerifyOption.PeerCa | VerifyOption.HostName;
        }

        [CmifCommand(0)]
        // SetSocketDescriptor(u32) -> u32
        public SslResult SetSocketDescriptor(int inputFd, out int outputFd)
        {
            outputFd = 0;
            
            if (_connection != null)
            {
                return SslResult.AlreadyInUse;
            }

            // TODO: this should probably use more official service interactions
            _bsdContext = BsdContext.GetContext(_processId);

            if (_bsdContext == null)
            {
                return SslResult.InvalidSocket;
            }

            int internalFd = _bsdContext.DuplicateFileDescriptor(inputFd);

            if (internalFd == -1)
            {
                return SslResult.InvalidSocket;
            }

            InitializeConnection(internalFd);

            outputFd = inputFd;

            if (_doNotClockSocket)
            {
                outputFd = -1;
            }

            return SslResult.Success;
        }

        private void InitializeConnection(int socketFd)
        {
            ISocket bsdSocket = _bsdContext.RetrieveSocket(socketFd);

            _connection = new SslManagedSocketConnection(_bsdContext, _sslVersion, socketFd, bsdSocket);
        }

        [CmifCommand(1)]
        // SetHostName(buffer<bytes, 5>)
        public SslResult SetHostName([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> hostName)
        {
            _hostName = Encoding.ASCII.GetString(hostName).Trim('\0');

            Logger.Info?.Print(LogClass.ServiceSsl, _hostName);

            return SslResult.Success;
        }

        [CmifCommand(2)]
        // SetVerifyOption(nn::ssl::sf::VerifyOption)
        public SslResult SetVerifyOption(VerifyOption verifyOption)
        {
            _verifyOption = verifyOption;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _verifyOption });

            return SslResult.Success;
        }

        [CmifCommand(3)]
        // SetIoMode(nn::ssl::sf::IoMode)
        public SslResult SetIoMode(IoMode ioMode)
        {
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            _ioMode = ioMode;

            _connection.Socket.Blocking = _ioMode == IoMode.Blocking;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _ioMode });

            return SslResult.Success;
        }

        [CmifCommand(4)]
        // GetSocketDescriptor() -> u32
        public SslResult GetSocketDescriptor(out int outputFd)
        {
            outputFd = _connection.SocketFd;

            return SslResult.Success;
        }

        [CmifCommand(5)]
        // GetHostName(buffer<bytes, 6>) -> u32
        public SslResult GetHostName(out int length, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> hostName)
        {
            Encoding.ASCII.GetBytes(_hostName, hostName);

            length = _hostName.Length;

            Logger.Info?.Print(LogClass.ServiceSsl, _hostName);

            return SslResult.Success;
        }

        [CmifCommand(6)]
        // GetVerifyOption() -> nn::ssl::sf::VerifyOption
        public SslResult GetVerifyOption(out VerifyOption verifyOption)
        {
            verifyOption = _verifyOption;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _verifyOption });

            return SslResult.Success;
        }

        [CmifCommand(7)]
        // GetIoMode() -> nn::ssl::sf::IoMode
        public SslResult GetIoMode(out IoMode ioMode)
        {
            ioMode = _ioMode;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _ioMode });

            return SslResult.Success;
        }

        [CmifCommand(8)]
        // DoHandshake()
        public SslResult DoHandshake()
        {
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            return _connection.Handshake(_hostName);
        }

        [CmifCommand(9)]
        // DoHandshakeGetServerCert() -> (u32, u32, buffer<bytes, 6>)
        public SslResult DoHandshakeGetServerCert(
            out int bufferSize, 
            out int certificateCount, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> certificates)
        {
            bufferSize = 0;
            certificateCount = 0;
            
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            SslResult result = _connection.Handshake(_hostName);

            if (result == SslResult.Success)
            {
                if (_getServerCertChain)
                {
                    result = _connection.GetServerCertificate(_hostName, certificates, out bufferSize, out certificateCount);
                }
            }

            return result;
        }

        [CmifCommand(10)]
        // Read() -> (u32, buffer<bytes, 6>)
        public SslResult Read(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            count = 0;
            
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            // TODO: Better error management.
            return _connection.Read(out count, buffer);
        }

        [CmifCommand(11)]
        // Write(buffer<bytes, 5>) -> s32
        public SslResult Write([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer, out int count)
        {
            count = 0;
            
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            // TODO: Better error management.
            return _connection.Write(out count, buffer);
        }

        [CmifCommand(12)]
        // Pending() -> s32
        public SslResult Pending(out int count)
        {
            count = 0;
            
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            count = _connection.Pending();

            return SslResult.Success;
        }

        [CmifCommand(13)]
        // Peek() -> (s32, buffer<bytes, 6>)
        public SslResult Peek(out int count, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            count = 0;
            
            if (_connection == null)
            {
                return SslResult.NoSocket;
            }

            // TODO: Better error management.
            return _connection.Peek(out count, buffer);
        }

        [CmifCommand(14)]
        // Poll(nn::ssl::sf::PollEvent poll_event, u32 timeout) -> nn::ssl::sf::PollEvent
        public SslResult Poll(PollEvent pollEvent, uint timeout, out PollEvent returnEvent)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(15)]
        // GetVerifyCertError()
        public SslResult GetVerifyCertError()
        {
            throw new NotImplementedException();
        }

        [CmifCommand(16)]
        // GetNeededServerCertBufferSize() -> u32
        public SslResult GetNeededServerCertBufferSize(out int size)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(17)]
        // SetSessionCacheMode(nn::ssl::sf::SessionCacheMode)
        public SslResult SetSessionCacheMode(SessionCacheMode sessionCacheMode)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { sessionCacheMode });

            _sessionCacheMode = sessionCacheMode;

            return SslResult.Success;
        }

        [CmifCommand(18)]
        // GetSessionCacheMode() -> nn::ssl::sf::SessionCacheMode
        public SslResult GetSessionCacheMode(out SessionCacheMode sessionCacheMode)
        {
            sessionCacheMode = _sessionCacheMode;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { _sessionCacheMode });

            return SslResult.Success;
        }

        [CmifCommand(19)]
        // FlushSessionCache()
        public SslResult FlushSessionCache()
        {
            throw new NotImplementedException();
        }

        [CmifCommand(20)]
        // SetRenegotiationMode(nn::ssl::sf::RenegotiationMode)
        public SslResult SetRenegotiationMode(RenegotiationMode renegotiationMode)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(21)]
        // GetRenegotiationMode() -> nn::ssl::sf::RenegotiationMode
        public SslResult GetRenegotiationMode(out RenegotiationMode renegotiationMode)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(22)]
        // SetOption(b8 value, nn::ssl::sf::OptionType option)
        public SslResult SetOption(bool value, OptionType option)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { option, value });

            return SetOptionImpl(option, value);
        }

        [CmifCommand(23)]
        // GetOption(nn::ssl::sf::OptionType) -> b8
        public SslResult GetOption(OptionType option, out bool value)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { option });

            SslResult result = GetOptionImpl(option, out value);

            return result;
        }

        [CmifCommand(24)]
        // GetVerifyCertErrors() -> (u32, u32, buffer<bytes, 6>)
        public SslResult GetVerifyCertErrors(
            out int unknown1, 
            out int unknown2, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(25)] // 4.0.0+
        // GetCipherInfo(u32) -> buffer<bytes, 6>
        public SslResult GetCipherInfo(int unknown, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(26)]
        // SetNextAlpnProto(buffer<bytes, 5>)
        public SslResult SetNextAlpnProto([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            _nextAplnProto = buffer.ToArray();

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { buffer.Length });

            return SslResult.Success;
        }

        [CmifCommand(27)]
        // GetNextAlpnProto(buffer<bytes, 6>) -> u32
        public SslResult GetNextAlpnProto(out int length, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            _nextAplnProto.AsSpan().CopyTo(buffer);

            length = _nextAplnProto.Length;

            Logger.Stub?.PrintStub(LogClass.ServiceSsl, new { buffer.Length });

            return SslResult.Success;
        }

        private SslResult SetOptionImpl(OptionType option, bool value)
        {
            switch (option)
            {
                case OptionType.DoNotCloseSocket:
                    _doNotClockSocket = value;
                    break;

                case OptionType.GetServerCertChain:
                    _getServerCertChain = value;
                    break;

                case OptionType.SkipDefaultVerify:
                    _skipDefaultVerify = value;
                    break;

                case OptionType.EnableAlpn:
                    _enableAlpn = value;
                    break;

                default:
                    Logger.Warning?.Print(LogClass.ServiceSsl, $"Unsupported option {option}");
                    return SslResult.InvalidOption;
            }

            return SslResult.Success;
        }

        private SslResult GetOptionImpl(OptionType option, out bool value)
        {
            switch (option)
            {
                case OptionType.DoNotCloseSocket:
                    value = _doNotClockSocket;
                    break;

                case OptionType.GetServerCertChain:
                    value = _getServerCertChain;
                    break;

                case OptionType.SkipDefaultVerify:
                    value = _skipDefaultVerify;
                    break;

                case OptionType.EnableAlpn:
                    value = _enableAlpn;
                    break;

                default:
                    Logger.Warning?.Print(LogClass.ServiceSsl, $"Unsupported option {option}");

                    value = false;
                    return SslResult.InvalidOption;
            }

            return SslResult.Success;
        }

        public void Dispose()
        {
            _connection?.Dispose();
        }
    }
}
