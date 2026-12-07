using LibHac.Tools.FsSystem.NcaUtils;
using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Sdk.Lr;
using Ryujinx.Horizon.Sdk.Ncm;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Text;

namespace Ryujinx.Horizon.Services.Ncm.Ipc
{
    partial class LocationResolver : ILocationResolver
    {
        private readonly StorageId _storageId;

        public LocationResolver(StorageId storageId)
        {
            _storageId = storageId;
        }

        [CmifCommand(0)]
        // ResolveProgramPath(u64 titleId)
        public NcmResult ResolveProgramPath(ulong titleId, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            if (ResolvePath(titleId, path, NcaContentType.Program))
            {
                return NcmResult.Success;
            }
            else
            {
                return NcmResult.ProgramLocationEntryNotFound;
            }
        }

        [CmifCommand(1)]
        // RedirectProgramPath(u64 titleId)
        public NcmResult RedirectProgramPath(ulong titleId, [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            RedirectPath(titleId, path, 0, NcaContentType.Program);

            return NcmResult.Success;
        }

        [CmifCommand(2)]
        // ResolveApplicationControlPath(u64 titleId)
        public NcmResult ResolveApplicationControlPath(ulong titleId, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            if (ResolvePath(titleId, path, NcaContentType.Control))
            {
                return NcmResult.Success;
            }
            else
            {
                return NcmResult.AccessDenied;
            }
        }

        [CmifCommand(3)]
        // ResolveApplicationHtmlDocumentPath(u64 titleId)
        public NcmResult ResolveApplicationHtmlDocumentPath(ulong titleId, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            if (ResolvePath(titleId, path, NcaContentType.Manual))
            {
                return NcmResult.Success;
            }
            else
            {
                return NcmResult.AccessDenied;
            }
        }

        [CmifCommand(4)]
        // ResolveDataPath(u64 titleId)
        public NcmResult ResolveDataPath(ulong dataId, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            if (ResolvePath(dataId, path, NcaContentType.Data) || ResolvePath(dataId, path, NcaContentType.PublicData))
            {
                return NcmResult.Success;
            }
            else
            {
                return NcmResult.AccessDenied;
            }
        }

        [CmifCommand(5)]
        // RedirectApplicationControlPath(u64 titleId)
        public NcmResult RedirectApplicationControlPath(ulong titleId, ulong unknown, [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            RedirectPath(titleId, path, 1, NcaContentType.Control);

            return NcmResult.Success;
        }

        [CmifCommand(6)]
        // RedirectApplicationHtmlDocumentPath(u64 titleId)
        public NcmResult RedirectApplicationHtmlDocumentPath(ulong titleId, ulong unknown, [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            RedirectPath(titleId, path, 1, NcaContentType.Manual);

            return NcmResult.Success;
        }

        [CmifCommand(7)]
        // ResolveApplicationLegalInformationPath(u64 titleId)
        public NcmResult ResolveApplicationLegalInformationPath(ulong titleId, [Buffer(HipcBufferFlags.Out | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            if (ResolvePath(titleId, path, NcaContentType.Manual))
            {
                return NcmResult.Success;
            }
            else
            {
                return NcmResult.AccessDenied;
            }
        }

        [CmifCommand(8)]
        // RedirectApplicationLegalInformationPath(u64 titleId)
        public NcmResult RedirectApplicationLegalInformationPath(ulong titleId, ulong unknown, [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            RedirectPath(titleId, path, 1, NcaContentType.Manual);

            return NcmResult.Success;
        }

        [CmifCommand(9)]
        // Refresh()
        public NcmResult Refresh()
        {
            NcmService.ContentManager.RefreshEntries(_storageId, 1);

            return NcmResult.Success;
        }

        [CmifCommand(10)]
        // RedirectApplicationProgramPath(u64 titleId)
        public NcmResult RedirectApplicationProgramPath(ulong titleId, ulong unknown, [Buffer(HipcBufferFlags.In | HipcBufferFlags.Pointer, 0x300)] Span<byte> path)
        {
            RedirectPath(titleId, path, 1, NcaContentType.Program);

            return NcmResult.Success;
        }

        [CmifCommand(11)]
        // ClearApplicationRedirection()
        public NcmResult ClearApplicationRedirection([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> buffer)
        {
            NcmService.ContentManager.RefreshEntries(_storageId, 1);

            return NcmResult.Success;
        }

        [CmifCommand(12)]
        // EraseProgramRedirection(u64 titleId)
        public NcmResult EraseProgramRedirection(ulong titleId)
        {
            DeleteContentPath(titleId, NcaContentType.Program);

            return NcmResult.Success;
        }

        [CmifCommand(13)]
        // EraseApplicationControlRedirection(u64 titleId)
        public NcmResult EraseApplicationControlRedirection(ulong titleId)
        {
            DeleteContentPath(titleId, NcaContentType.Control);

            return NcmResult.Success;
        }

        [CmifCommand(14)]
        // EraseApplicationHtmlDocumentRedirection(u64 titleId)
        public NcmResult EraseApplicationHtmlDocumentRedirection(ulong titleId)
        {
            DeleteContentPath(titleId, NcaContentType.Manual);

            return NcmResult.Success;
        }

        [CmifCommand(15)]
        // EraseApplicationLegalInformationRedirection(u64 titleId)
        public NcmResult EraseApplicationLegalInformationRedirection(ulong titleId)
        {
            DeleteContentPath(titleId, NcaContentType.Manual);

            return NcmResult.Success;
        }

        private void RedirectPath(ulong titleId, Span<byte> path, int flag, NcaContentType contentType)
        {
            string contentPath = StringUtils.ReadUtf8String(path, out _);
            LocationEntry newLocation = new(contentPath, flag, titleId, contentType);

            NcmService.ContentManager.RedirectLocation(newLocation, _storageId);
        }

        private bool ResolvePath(ulong titleId, Span<byte> path, NcaContentType contentType)
        {
            string contentPath = NcmService.ContentManager.GetInstalledContentPath(titleId, _storageId, NcaContentType.Program);

            if (!string.IsNullOrWhiteSpace(contentPath))
            {
                Encoding.UTF8.GetBytes(contentPath).AsSpan().CopyTo(path);
            }
            else
            {
                return false;
            }

            return true;
        }

        private void DeleteContentPath(ulong titleId, NcaContentType contentType)
        {
            string _ = NcmService.ContentManager.GetInstalledContentPath(titleId, _storageId, NcaContentType.Manual);

            NcmService.ContentManager.ClearEntry(titleId, NcaContentType.Manual, _storageId);
        }
    }
}
