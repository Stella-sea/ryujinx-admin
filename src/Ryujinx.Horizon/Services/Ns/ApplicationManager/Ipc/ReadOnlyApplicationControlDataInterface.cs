using Ryujinx.Common.Utilities;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Ns;
using Ryujinx.Horizon.Sdk.Ns.Detail;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Ns.ApplicationManager.Ipc
{
    partial class ReadOnlyApplicationControlDataInterface : IReadOnlyApplicationControlDataInterface
    {
        private ApplicationControlProperty _nacp;
        private bool _isCached;
        
        [CmifCommand(0)]
        // GetApplicationControlData(u8, u64) -> (unknown<4>, buffer<unknown, 6>)
        public NsResult GetApplicationControlData(
            ApplicationControlSource source, 
            ulong titleId, 
            out uint actualSize, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            actualSize = 0;
            
            if (source == ApplicationControlSource.CacheOnly && !_isCached)
            {
                return NsResult.UnexpectedStorageId;
            }
            
            using ArpApi arp = new();

            if (source == ApplicationControlSource.StorageOnly || !_isCached)
            {
                arp.GetApplicationInstanceId(out ulong applicationInstanceId, titleId);
                arp.GetApplicationControlProperty(out _nacp, applicationInstanceId);
                
                _isCached = true;
            }

            Span<byte> nacpBuffer = SpanHelpers.AsByteSpan(ref _nacp);
            
            nacpBuffer.CopyTo(buffer);
            
            actualSize = (uint)nacpBuffer.Length;

            return NsResult.Success;
        }
    }
}
