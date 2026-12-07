using Ryujinx.Horizon.Sdk.Ncm;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Lr
{
    interface ILocationResolver : IServiceObject
    {
        public NcmResult ResolveProgramPath(ulong titleId, Span<byte> path);
        public NcmResult RedirectProgramPath(ulong titleId, Span<byte> path);
        public NcmResult ResolveApplicationControlPath(ulong titleId, Span<byte> path);
        public NcmResult ResolveApplicationHtmlDocumentPath(ulong titleId, Span<byte> path);
        public NcmResult ResolveDataPath(ulong dataId, Span<byte> path);
        public NcmResult RedirectApplicationControlPath(ulong titleId, ulong unknown, Span<byte> path);
        public NcmResult RedirectApplicationHtmlDocumentPath(ulong titleId, ulong unknown, Span<byte> path);
        public NcmResult ResolveApplicationLegalInformationPath(ulong titleId, Span<byte> path);
        public NcmResult RedirectApplicationLegalInformationPath(ulong titleId, ulong unknown, Span<byte> path);
        public NcmResult Refresh();
        public NcmResult RedirectApplicationProgramPath(ulong titleId, ulong unknown, Span<byte> path);
        public NcmResult ClearApplicationRedirection(Span<byte> buffer);
        public NcmResult EraseProgramRedirection(ulong titleId);
        public NcmResult EraseApplicationControlRedirection(ulong titleId);
        public NcmResult EraseApplicationHtmlDocumentRedirection(ulong titleId);
        public NcmResult EraseApplicationLegalInformationRedirection(ulong titleId);
    }
}
