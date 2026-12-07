using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Socket.Resolver.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Socket.Resolver
{
    interface IResolver : IServiceObject
    {
        public SfdnsresResult SetDnsAddressesPrivateRequest(uint cancelHandleRequest, Span<byte> buffer);
        public SfdnsresResult GetDnsAddressPrivateRequest(uint cancelHandleRequest, Span<byte> buffer);
        public SfdnsresResult GetHostByNameRequest(
            uint enableNsdResolve,
            uint timeOut,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> hostBuffer,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            Span<byte> response);
        
        public SfdnsresResult GetHostByAddrRequest(
            uint socketLength,
            uint type,
            uint timeOut,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> inputBuffer,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            Span<byte> response);
        
        public SfdnsresResult GetHostStringErrorRequest(NetDbError errorCode, Span<byte> buffer);
        public SfdnsresResult GetGaiStringErrorRequest(GaiError errorCode, Span<byte> buffer);
        public SfdnsresResult GetAddrInfoRequest(
            uint enableNsdResolve,
            uint timeOut,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> host,
            Span<byte> service,
            Span<byte> hints,
            out NetDbError netDbErrorCode,
            out GaiError errno,
            out uint serializedSize,
            Span<byte> response);
        
        public SfdnsresResult GetCancelHandleRequest(ulong pid, ulong pidPlaceHolder, out uint cancelHandleRequest);
        public SfdnsresResult CancelRequest(uint cancelHandleRequest, ulong pid, ulong pidPlaceHolder);
        public SfdnsresResult GetHostByNameRequestWithOptions(
            uint enableNsdResolve,
            uint timeOut,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> hostBuffer,
            Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            Span<byte> response);

        public SfdnsresResult GetHostByAddrRequestWithOptions(
            uint socketLength,
            uint type,
            uint timeOut,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> inputBuffer,
            Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            Span<byte> response);

        public SfdnsresResult GetAddrInfoRequestWithOptions(
            uint enableNsdResolve,
            uint unknown,
            ulong pid,
            ulong pidPlaceholder,
            Span<byte> host,
            Span<byte> service,
            Span<byte> hints,
            Span<byte> options,
            out uint serializedSize,
            out GaiError errno,
            out NetDbError netDbErrorCode,
            Span<byte> response);

        public SfdnsresResult ResolverSetOptionRequest(
            ulong unknown,
            ulong pid,
            ulong pidPlaceholder, 
            Span<byte> buffer,
            out GaiError errno,
            out NetDbError netDbErrorCode);
        
        public SfdnsresResult AtmosphereReloadHostsFile();
    }
}
