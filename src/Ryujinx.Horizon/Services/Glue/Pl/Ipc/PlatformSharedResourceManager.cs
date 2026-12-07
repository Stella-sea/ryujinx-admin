using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Pl;
using Ryujinx.Horizon.Sdk.Pl.SharedResource.Detail;
using Ryujinx.Horizon.Sdk.Pl.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Glue.Pl.Ipc
{
    partial class PlatformSharedResourceManager : IPlatformSharedResourceManager
    {
        private int _fontSharedMemHandle;

        [CmifCommand(0)]
        // RequestLoad(u32)
        public PlResult RequestLoad(SharedFontType fontType)
        {
            // We don't need to do anything here because we do lazy initialization
            // on SharedFontManager (the font is loaded when necessary).
            return PlResult.Success;
        }

        [CmifCommand(1)]
        // GetLoadState(u32) -> u32
        public PlResult GetLoadState(SharedFontType fontType, out uint loadState)
        {
            // 1 (true) indicates that the font is already loaded.
            // All fonts are already loaded.
            loadState = 1;

            return PlResult.Success;
        }

        [CmifCommand(2)]
        // GetFontSize(u32) -> u32
        public PlResult GetFontSize(SharedFontType fontType, out int fontSize)
        {
            fontSize = GlueService.SharedFontManager.GetFontSize(fontType);

            return PlResult.Success;
        }

        [CmifCommand(3)]
        // GetSharedMemoryAddressOffset(u32) -> u32
        public PlResult GetSharedMemoryAddressOffset(SharedFontType fontType, out int offset)
        {
            offset = GlueService.SharedFontManager.GetSharedMemoryAddressOffset(fontType);

            return PlResult.Success;
        }

        [CmifCommand(4)]
        // GetSharedMemoryNativeHandle() -> handle<copy>
        public PlResult GetSharedMemoryNativeHandle([CopyHandle] out int nativeHandle)
        {
            GlueService.SharedFontManager.EnsureInitialized();

            if (_fontSharedMemHandle == 0)
            {
                if (Horizon.GetCurrentProcess().HandleTable.GenerateHandle(GlueService.SharedFontManager.FontSharedMem, out _fontSharedMemHandle) != Result.Success)
                {
                    throw new InvalidOperationException("Out of handles!");
                }
            }

            nativeHandle = _fontSharedMemHandle;

            return PlResult.Success;
        }

        [CmifCommand(5)]
        // GetSharedFontInOrderOfPriority(bytes<8, 1>) -> (u8, u32, buffer<unknown, 6>, buffer<unknown, 6>, buffer<unknown, 6>)
        public PlResult GetSharedFontInOrderOfPriority(
            long languageCode, 
            out bool fontsAreLoaded, 
            out int count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<SharedFontType> fontTypes, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<int> fontOffsets, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<int> fontSizes)
        {
            count = 0;

            for (SharedFontType type = 0; type < SharedFontType.Count; type++)
            {
                int offset = (int)type;

                if (!AddFontToOrderOfPriorityList(type, offset, fontTypes, fontOffsets, fontSizes))
                {
                    break;
                }

                count++;
            }

            // The first return value is a boolean "fonts_are_loaded" flag (u8), not a count.
            // Some titles (e.g. newer SDK builds) validate it strictly against 1, so writing
            // the font count here (e.g. 6) makes them reject the result and spin re-opening pl:u.
            fontsAreLoaded = true;

            return PlResult.Success;
        }

        [CmifCommand(6)] // 4.0.0+
        // GetSharedFontInOrderOfPriorityForSystem(bytes<8, 1>) -> (u8, u32, buffer<unknown, 6>, buffer<unknown, 6>, buffer<unknown, 6>)
        public PlResult GetSharedFontInOrderOfPriorityForSystem(
            long languageCode,
            out bool fontsAreLoaded,
            out int count,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<SharedFontType> fontTypes,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<int> fontOffsets,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<int> fontSizes)
        {
            // TODO: Check the differencies with GetSharedFontInOrderOfPriority.

            return GetSharedFontInOrderOfPriority(languageCode, out fontsAreLoaded, out count, fontTypes, fontOffsets, fontSizes);
        }

        private bool AddFontToOrderOfPriorityList(
            SharedFontType fontType, 
            int index,
            Span<SharedFontType> fontTypes, 
            Span<int> fontOffsets, 
            Span<int> fontSizes) 
        {
            if (index >= fontTypes.Length ||
                index >= fontOffsets.Length ||
                index >= fontSizes.Length)
            {
                return false;
            }

            fontTypes[index] = fontType;
            fontOffsets[index] = GlueService.SharedFontManager.GetSharedMemoryAddressOffset(fontType);
            fontSizes[index] = GlueService.SharedFontManager.GetFontSize(fontType);

            return true;
        }
    }
}
