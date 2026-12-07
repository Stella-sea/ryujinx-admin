using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using System.Numerics;

namespace Ryujinx.Horizon.Sdk.Hid.Types
{
    public struct SixAxisInput
    {
        public PlayerIndex PlayerId;
        public Vector3 Accelerometer;
        public Vector3 Gyroscope;
        public Vector3 Rotation;
        public float[] Orientation;
    }
}
