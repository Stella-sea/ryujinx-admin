using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Pdm.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x18)]
    public struct ApplicationPlayStatistics
    {
        public ulong TitleId;
        public long TotalPlayTime; // In nanoseconds.
        public long TotalLaunchCount;
    }
}
