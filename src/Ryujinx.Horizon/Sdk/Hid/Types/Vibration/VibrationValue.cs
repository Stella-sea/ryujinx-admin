using System;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Hid.Types.Vibration
{
    [StructLayout(LayoutKind.Sequential, Size = 0x10, Pack = 0x4)]
    public struct VibrationValue
    {
        public float AmplitudeLow;
        public float FrequencyLow;
        public float AmplitudeHigh;
        public float FrequencyHigh;

        public readonly override bool Equals(object obj)
        {
            return obj is VibrationValue value &&
                   AmplitudeLow == value.AmplitudeLow &&
                   AmplitudeHigh == value.AmplitudeHigh;
        }

        public readonly override int GetHashCode()
        {
            return HashCode.Combine(AmplitudeLow, AmplitudeHigh);
        }

        public static bool operator ==(VibrationValue left, VibrationValue right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(VibrationValue left, VibrationValue right)
        {
            return !(left == right);
        }
    }
}
