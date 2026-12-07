using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Nsd;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Socket.Resolver;
using Ryujinx.Horizon.Sdk.Socket.Resolver.Types;
using Ryujinx.Horizon.Services.Sockets.Nsd;
using Ryujinx.Horizon.Services.Sockets.Sfdnsres.Proxy;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Services.Sockets.Sfdnsres.Ipc
{
    partial class Resolver : IResolver
    {
        public Resolver()
        {
            DnsMitmResolver.Instance.ReloadEntries();
        }

        [CmifCommand(0)]
        // SetDnsAddressesPrivateRequest(u32, buffer<unknown, 5, 0>)
        public SfdnsresResult SetDnsAddressesPrivateRequest(uint cancelHandleRequest, [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            // TODO: This is stubbed in 2.0.0+, reverse 1.0.0 version for the sake of completeness.
            Logger.Stub?.PrintStub(LogClass.ServiceSfdnsres, new { cancelHandleRequest });

            return SfdnsresResult.ResultInternalError;
        }

        [CmifCommand(1)]
        // GetDnsAddressPrivateRequest(u32) -> buffer<unknown, 6, 0>
        public SfdnsresResult GetDnsAddressPrivateRequest(uint cancelHandleRequest, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            // TODO: This is stubbed in 2.0.0+, reverse 1.0.0 version for the sake of completeness.
            Logger.Stub?.PrintStub(LogClass.ServiceSfdnsres, new { cancelHandleRequest });

            return SfdnsresResult.ResultInternalError;
        }

        [CmifCommand(2)]
        // GetHostByNameRequest(u8, u32, u64, pid, buffer<unknown, 21, 0>) -> (u32, u32, u32, buffer<unknown, 22, 0>)
        public SfdnsresResult GetHostByNameRequest(
            uint enableNsdResolve,
            uint timeOut,
            [ClientProcessId] ulong pid,
            ulong pidPlaceHolder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> hostBuffer,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> response)
        {
            return GetHostByNameRequestImpl(
                hostBuffer,
                response,
                false,
                default,
                (enableNsdResolve & 1) != 0,
                timeOut,
                pid,
                out netDbErrorCode,
                out errno,
                out serializedSize);
        }

        [CmifCommand(3)]
        // GetHostByAddrRequest(u32, u32, u32, u64, pid, buffer<unknown, 5, 0>) -> (u32, u32, u32, buffer<unknown, 6, 0>)
        public SfdnsresResult GetHostByAddrRequest(
            uint socketLength,
            uint type,
            uint timeOut,
            [ClientProcessId] ulong pid,
            ulong pidPlaceHolder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> inputBuffer,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> response)
        {

            return GetHostByAddrRequestImpl(
                inputBuffer, 
                response, 
                false,
                default,
                socketLength,
                type,
                timeOut, 
                pid, 
                out netDbErrorCode, 
                out errno, 
                out serializedSize);
        }

        [CmifCommand(4)]
        // GetHostStringErrorRequest(u32) -> buffer<unknown, 6, 0>
        public SfdnsresResult GetHostStringErrorRequest(
            NetDbError errorCode, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            string errorString = errorCode switch
            {
                NetDbError.Success => "Resolver Error 0 (no error)",
                NetDbError.HostNotFound => "Unknown host",
                NetDbError.TryAgain => "Host name lookup failure",
                NetDbError.NoRecovery => "Unknown server error",
                NetDbError.NoData => "No address associated with name",
                _ => (errorCode <= NetDbError.Internal) ? "Resolver internal error" : "Unknown resolver error",
            };

            if ((errorString.Length + 1) <= buffer.Length)
            {
                Encoding.ASCII.GetBytes(errorString + '\0').AsSpan().CopyTo(buffer);

                return SfdnsresResult.Success;
            }

            return SfdnsresResult.ResultInternalError;
        }

        [CmifCommand(5)]
        // GetGaiStringErrorRequest(u32) -> buffer<byte, 6, 0>
        public SfdnsresResult GetGaiStringErrorRequest(
            GaiError errorCode, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            if (errorCode > GaiError.Max)
            {
                errorCode = GaiError.Max;
            }

            string errorString = errorCode switch
            {
                GaiError.AddressFamily => "Address family for hostname not supported",
                GaiError.Again => "Temporary failure in name resolution",
                GaiError.BadFlags => "Invalid value for ai_flags",
                GaiError.Fail => "Non-recoverable failure in name resolution",
                GaiError.Family => "ai_family not supported",
                GaiError.Memory => "Memory allocation failure",
                GaiError.NoData => "No address associated with hostname",
                GaiError.NoName => "hostname nor servname provided, or not known",
                GaiError.Service => "servname not supported for ai_socktype",
                GaiError.SocketType => "ai_socktype not supported",
                GaiError.System => "System error returned in errno",
                GaiError.BadHints => "Invalid value for hints",
                GaiError.Protocol => "Resolved protocol is unknown",
                GaiError.Overflow => "Argument buffer overflow",
                GaiError.Max => "Unknown error",
                _ => "Success",
            };

            if ((errorString.Length + 1) <= buffer.Length)
            {
                Encoding.ASCII.GetBytes(errorString + '\0').AsSpan().CopyTo(buffer);

                return SfdnsresResult.Success;
            }

            return SfdnsresResult.ResultInternalError;
        }

        [CmifCommand(6)]
        // GetAddrInfoRequest(bool enable_nsd_resolve, u32, u64 pid_placeholder, pid, buffer<i8, 5, 0> host, buffer<i8, 5, 0> service, buffer<packed_addrinfo, 5, 0> hints) -> (i32 ret, u32 bsd_errno, u32 packed_addrinfo_size, buffer<packed_addrinfo, 6, 0> response)
        public SfdnsresResult GetAddrInfoRequest(
            uint enableNsdResolve,
            uint unknown,
            [ClientProcessId] ulong pid,
            ulong pidPlaceHolder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> host,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> service,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> hints,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> response)
        {
            return GetAddrInfoRequestImpl(
                host,
                service,
                hints,
                response,
                false,
                default,
                (enableNsdResolve & 1) != 0,
                unknown,
                pid,
                out netDbErrorCode,
                out errno,
                out serializedSize);
        }

        [CmifCommand(8)]
        // GetCancelHandleRequest(u64, pid) -> u32
        public SfdnsresResult GetCancelHandleRequest([ClientProcessId] ulong pid, ulong pidPlaceHolder, out uint cancelHandleRequest)
        {
            cancelHandleRequest = 0;

            Logger.Stub?.PrintStub(LogClass.ServiceSfdnsres, new { cancelHandleRequest });

            return SfdnsresResult.Success;
        }

        [CmifCommand(9)]
        // CancelRequest(u32, u64, pid)
        public SfdnsresResult CancelRequest(uint cancelHandleRequest, [ClientProcessId] ulong pid, ulong pidPlaceHolder)
        {
            Logger.Stub?.PrintStub(LogClass.ServiceSfdnsres, new { cancelHandleRequest });

            return SfdnsresResult.Success;
        }

        [CmifCommand(10)] // 5.0.0+
        // GetHostByNameRequestWithOptions(u8, u32, u64, pid, buffer<unknown, 0x21, 0>, buffer<unknown, 0x21, 0>) -> (u32, u32, u32, buffer<unknown, 0x22, 0>)
        public SfdnsresResult GetHostByNameRequestWithOptions(
            uint enableNsdResolve,
            uint timeOut,
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> hostBuffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> response)
        {
            return GetHostByNameRequestImpl(
                hostBuffer,
                response,
                true,
                options,
                (enableNsdResolve & 1) != 0,
                timeOut,
                pid,
                out netDbErrorCode,
                out errno,
                out serializedSize);
        }

        [CmifCommand(11)] // 5.0.0+
        // GetHostByAddrRequestWithOptions(u32, u32, u32, u64, pid, buffer<unknown, 0x21, 0>, buffer<unknown, ox21, 0>) -> (u32, u32, u32, buffer<unknown, 0x22, 0>)
        public SfdnsresResult GetHostByAddrRequestWithOptions(
            uint socketLength,
            uint type,
            uint timeOut,
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> inputBuffer,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> response)
        {
            return GetHostByAddrRequestImpl(
                inputBuffer,
                response,
                true,
                options,
                socketLength,
                type,
                timeOut,
                pid,
                out netDbErrorCode,
                out errno,
                out serializedSize);
        }

        [CmifCommand(12)] // 5.0.0+
        // GetAddrInfoRequestWithOptions(bool enable_nsd_resolve, u32, u64 pid_placeholder, pid, buffer<i8, 5, 0> host, buffer<i8, 5, 0> service, buffer<packed_addrinfo, 5, 0> hints, buffer<unknown, 0x21, 0>) -> (i32 ret, u32 bsd_errno, u32 unknown, u32 packed_addrinfo_size, buffer<packed_addrinfo, 0x22, 0> response)
        public SfdnsresResult GetAddrInfoRequestWithOptions(
            uint enableNsdResolve,
            uint unknown,
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> host,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> service,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> hints,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.AutoSelect)] Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.AutoSelect)] Span<byte> response)
        {
            return GetAddrInfoRequestImpl(
                host,
                service,
                hints,
                response,
                true,
                options,
                (enableNsdResolve & 1) != 0,
                unknown,
                pid,
                out netDbErrorCode,
                out errno,
                out serializedSize);
        }

        [CmifCommand(14)] // 5.0.0+
        // ResolverSetOptionRequest(buffer<unknown, 5, 0>, u64 unknown, u64 pid_placeholder, pid) -> (i32 ret, u32 bsd_errno)
        public SfdnsresResult ResolverSetOptionRequest(
            ulong unknown, 
            [ClientProcessId] ulong pid,
            ulong pidPlaceholder, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer,
            out GaiError errno,
            out NetDbError netDbErrorCode)
        {
            // TODO: Parse and use options.

            Logger.Stub?.PrintStub(LogClass.ServiceSfdnsres, new { unknown });

            netDbErrorCode = NetDbError.Success;
            errno = GaiError.Success;

            return SfdnsresResult.Success;
        }

        // Atmosphère extension for dns_mitm
        [CmifCommand(65000)]
        // AtmosphereReloadHostsFile()
        public SfdnsresResult AtmosphereReloadHostsFile()
        {
            DnsMitmResolver.Instance.ReloadEntries();

            return SfdnsresResult.Success;
        }

        private static SfdnsresResult GetHostByNameRequestImpl(
            Span<byte> hostBuffer,
            Span<byte> response,
            bool withOptions,
            Span<byte> options,
            bool enableNsdResolve,
            uint timeOut, // TODO: Use params.
            ulong pid, // TODO: Use params.
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize)
        {
            string host = StringUtils.ReadAsciiString(hostBuffer, out _);

            if (host != "localhost" && !Device.Current.EnableInternetAccess)
            {
                Logger.Info?.Print(LogClass.ServiceSfdnsres, $"Guest network access disabled, DNS Blocked: {host}");

                serializedSize = 0;
                errno = GaiError.NoData;
                netDbErrorCode = NetDbError.HostNotFound;

                return SfdnsresResult.Success;
            }

            if (withOptions)
            {
                // TODO: Parse and use options.
            }

            IPHostEntry hostEntry = null;

            netDbErrorCode = NetDbError.Success;
            errno = GaiError.Overflow;
            serializedSize = 0;

            if (host.Length <= byte.MaxValue)
            {
                if (enableNsdResolve)
                {
                    if (FqdnResolver.Resolve(host, out string newAddress) == NsdResult.Success)
                    {
                        host = newAddress;
                    }
                }

                string targetHost = host;

                if (DnsBlacklist.IsHostBlocked(host))
                {
                    Logger.Info?.Print(LogClass.ServiceSfdnsres, $"DNS Blocked: {host}");

                    netDbErrorCode = NetDbError.HostNotFound;
                    errno = GaiError.NoData;
                }
                else
                {
                    Logger.Info?.Print(LogClass.ServiceSfdnsres, $"Trying to resolve: {host}");

                    try
                    {
                        hostEntry = DnsMitmResolver.Instance.ResolveAddress(targetHost);
                    }
                    catch (SocketException exception)
                    {
                        netDbErrorCode = ConvertSocketErrorCodeToNetDbError(exception.ErrorCode);
                        errno = ConvertSocketErrorCodeToGaiError(exception.ErrorCode, errno);
                    }
                }
            }
            else
            {
                netDbErrorCode = NetDbError.HostNotFound;
            }

            if (hostEntry != null)
            {
                IEnumerable<IPAddress> addresses = GetIpv4Addresses(hostEntry);

                if (!addresses.Any())
                {
                    errno = GaiError.NoData;
                    netDbErrorCode = NetDbError.NoAddress;
                }
                else
                {
                    errno = GaiError.Success;
                    serializedSize = SerializeHostEntries(response, hostEntry, addresses);
                }
            }

            return SfdnsresResult.Success;
        }

        private static SfdnsresResult GetHostByAddrRequestImpl(
            Span<byte> inputBuffer,
            Span<byte> response,
            bool withOptions,
            Span<byte> options,
            uint socketLength, // TODO: Use params.
            uint type, // TODO: Use params.
            uint timeOut, // TODO: Use params.
            ulong pid, // TODO: Use params.
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize)
        {
            if (!Device.Current.EnableInternetAccess)
            {
                Logger.Info?.Print(LogClass.ServiceSfdnsres, "Guest network access disabled, DNS Blocked.");

                serializedSize = 0;
                errno = GaiError.NoData;
                netDbErrorCode = NetDbError.HostNotFound;

                return SfdnsresResult.Success;
            }
            
            if (withOptions)
            {
                // TODO: Parse and use options.
            }

            IPHostEntry hostEntry = null;

            netDbErrorCode = NetDbError.Success;
            errno = GaiError.AddressFamily;
            serializedSize = 0;

            if (inputBuffer.Length == 4)
            {
                try
                {
                    IPAddress address = new(inputBuffer);

                    hostEntry = Dns.GetHostEntry(address);
                }
                catch (SocketException exception)
                {
                    netDbErrorCode = ConvertSocketErrorCodeToNetDbError(exception.ErrorCode);
                    errno = ConvertSocketErrorCodeToGaiError(exception.ErrorCode, errno);
                }
            }
            else
            {
                netDbErrorCode = NetDbError.NoAddress;
            }

            if (hostEntry != null)
            {
                errno = GaiError.Success;
                serializedSize = SerializeHostEntries(response, hostEntry, GetIpv4Addresses(hostEntry));
            }

            return SfdnsresResult.Success;
        }

        private static uint SerializeHostEntries(Span<byte> response, IPHostEntry hostEntry, IEnumerable<IPAddress> addresses = null)
        {
            int bufferPosition = 0;

            string hostName = hostEntry.HostName + '\0';

            // h_name
            Encoding.ASCII.GetBytes(hostName).AsSpan().CopyTo(response[bufferPosition..]);
            bufferPosition += hostName.Length;

            // h_aliases list size
            MemoryMarshal.Write(response[bufferPosition..], BinaryPrimitives.ReverseEndianness(hostEntry.Aliases.Length));
            bufferPosition += sizeof(int);

            // Actual aliases
            foreach (string alias in hostEntry.Aliases)
            {
                Encoding.ASCII.GetBytes(alias + '\0').AsSpan().CopyTo(response[bufferPosition..]);
                bufferPosition += alias.Length + 1;
            }

            // h_addrtype but it's a short (also only support IPv4)
            MemoryMarshal.Write(response[bufferPosition..], BinaryPrimitives.ReverseEndianness((short)AddressFamily.InterNetwork));
            bufferPosition += sizeof(short);

            // h_length but it's a short
            MemoryMarshal.Write(response[bufferPosition..], BinaryPrimitives.ReverseEndianness((short)4));
            bufferPosition += sizeof(short);

            // Ip address count, we can only support ipv4 (blame Nintendo)
            MemoryMarshal.Write(response[bufferPosition..], addresses != null ? BinaryPrimitives.ReverseEndianness(addresses.Count()) : 0);
            bufferPosition += sizeof(int);

            if (addresses != null)
            {
                foreach (IPAddress ip in addresses)
                {
                    MemoryMarshal.Write(response[bufferPosition..], BinaryPrimitives.ReverseEndianness(BitConverter.ToInt32(ip.GetAddressBytes(), 0)));
                    bufferPosition += sizeof(int);
                }
            }

            return (uint)bufferPosition;
        }

        private static SfdnsresResult GetAddrInfoRequestImpl(
            Span<byte> hostBuffer,
            Span<byte> serviceBuffer,
            Span<byte> hintsBuffer,
            Span<byte> response,
            bool withOptions,
            Span<byte> options,
            bool enableNsdResolve, // TODO: Use params.
            uint unknown, // TODO: Use params.
            ulong pid, // TODO: Use params.
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize)
        {
            string host = StringUtils.ReadAsciiString(hostBuffer, out _);
            string service = StringUtils.ReadAsciiString(serviceBuffer, out _);

            if (!Device.Current.EnableInternetAccess)
            {
                Logger.Info?.Print(LogClass.ServiceSfdnsres, $"Guest network access disabled, DNS Blocked: {host}");

                serializedSize = 0;
                errno =  GaiError.NoData;
                netDbErrorCode = NetDbError.HostNotFound;

                return SfdnsresResult.Success;
            }

            // NOTE: We ignore hints for now.
#pragma warning disable IDE0059 // Remove unnecessary value assignment
            List<AddrInfoSerialized> hints = DeserializeAddrInfos(hintsBuffer);
#pragma warning restore IDE0059

            if (withOptions)
            {
                // TODO: Find unknown, Parse and use options.
            }

            IPHostEntry hostEntry = null;

            netDbErrorCode = NetDbError.Success;
            errno = GaiError.AddressFamily;
            serializedSize = 0;

            if (host.Length <= byte.MaxValue)
            {
                if (enableNsdResolve)
                {
                    if (FqdnResolver.Resolve(host, out string newAddress) == NsdResult.Success)
                    {
                        host = newAddress;
                    }
                }

                string targetHost = host;

                if (DnsBlacklist.IsHostBlocked(host))
                {
                    Logger.Info?.Print(LogClass.ServiceSfdnsres, $"DNS Blocked: {host}");

                    netDbErrorCode = NetDbError.HostNotFound;
                    errno = GaiError.NoData;
                }
                else
                {
                    Logger.Info?.Print(LogClass.ServiceSfdnsres, $"Trying to resolve: {host}");

                    try
                    {
                        hostEntry = DnsMitmResolver.Instance.ResolveAddress(targetHost);
                    }
                    catch (SocketException exception)
                    {
                        netDbErrorCode = ConvertSocketErrorCodeToNetDbError(exception.ErrorCode);
                        errno = ConvertSocketErrorCodeToGaiError(exception.ErrorCode, errno);
                    }
                }
            }
            else
            {
                netDbErrorCode = NetDbError.NoAddress;
            }

            if (hostEntry != null)
            {
                if (int.TryParse(service, out int port) || string.IsNullOrEmpty(service))
                {
                    errno = GaiError.Success;
                    serializedSize = SerializeAddrInfos(response, hostEntry, port);
                }
                else
                {
                    errno = GaiError.Service;
                }
            }

            return SfdnsresResult.Success;
        }

        private static List<AddrInfoSerialized> DeserializeAddrInfos(ReadOnlySpan<byte> data)
        {
            List<AddrInfoSerialized> result = [];

            while (!data.IsEmpty)
            {
                AddrInfoSerialized info = AddrInfoSerialized.Read(data, out data);

                if (info == null)
                {
                    break;
                }

                result.Add(info);
            }

            return result;
        }

        private static uint SerializeAddrInfos(Span<byte> response, IPHostEntry hostEntry, int port)
        {
            int bufferPosition = 0;
            
            byte[] hostName = Encoding.ASCII.GetBytes(hostEntry.HostName + '\0');
#pragma warning restore IDE0059

            for (int i = 0; i < hostEntry.AddressList.Length; i++)
            {
                IPAddress ip = hostEntry.AddressList[i];

                if (ip.AddressFamily != AddressFamily.InterNetwork)
                {
                    continue;
                }

                // NOTE: 0 = Any
                AddrInfoSerializedHeader header = new(ip, 0);
                AddrInfo4 addr = new(ip, (short)port);
                AddrInfoSerialized info = new(header, addr, null, hostEntry.HostName);

                bufferPosition += info.Write(response[bufferPosition..]);
            }

            uint sentinel = 0;
            MemoryMarshal.Write(response[bufferPosition..], in sentinel);
            bufferPosition += sizeof(uint);

            return (uint)bufferPosition;
        }

        private static IEnumerable<IPAddress> GetIpv4Addresses(IPHostEntry hostEntry)
        {
            return hostEntry.AddressList.Where(x => x.AddressFamily == AddressFamily.InterNetwork);
        }

        private static NetDbError ConvertSocketErrorCodeToNetDbError(int errorCode)
        {
            return errorCode switch
            {
                11001 => NetDbError.HostNotFound,
                11002 => NetDbError.TryAgain,
                11003 => NetDbError.NoRecovery,
                11004 => NetDbError.NoData,
                _ => NetDbError.Internal,
            };
        }

        private static GaiError ConvertSocketErrorCodeToGaiError(int errorCode, GaiError errno)
        {
            return errorCode switch
            {
                11001 => GaiError.NoData,
                10060 => GaiError.Again,
                _ => errno,
            };
        }
    }
}
