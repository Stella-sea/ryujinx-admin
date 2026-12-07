using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.TouchScreen;

namespace Ryujinx.Horizon.Sdk.Hid.Types
{
    public struct TouchPoint
    {
        public TouchAttribute Attribute;
        public uint X;
        public uint Y;
        public uint DiameterX;
        public uint DiameterY;
        public uint Angle;
    }
}
