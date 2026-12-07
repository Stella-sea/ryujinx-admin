using Ryujinx.Horizon.Sdk.Pl.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Pl.SharedResource.Detail
{
    interface IPlatformSharedResourceManager : IServiceObject
    {
        public PlResult RequestLoad(SharedFontType fontType);
        public PlResult GetLoadState(SharedFontType fontType, out uint loadState);
        public PlResult GetFontSize(SharedFontType fontType, out int fontSize);
        public PlResult GetSharedMemoryAddressOffset(SharedFontType fontType, out int offset);
        public PlResult GetSharedMemoryNativeHandle(out int nativeHandle);

        public PlResult GetSharedFontInOrderOfPriority(
            long languageCode, 
            out bool fontsAreLoaded, 
            out int count,
            Span<SharedFontType> fontTypes, 
            Span<int> fontOffsets, 
            Span<int> fontSizes);

        public PlResult GetSharedFontInOrderOfPriorityForSystem(
            long languageCode,
            out bool fontsAreLoaded,
            out int count,
            Span<SharedFontType> fontTypes,
            Span<int> fontOffsets,
            Span<int> fontSizes);
    }
}
