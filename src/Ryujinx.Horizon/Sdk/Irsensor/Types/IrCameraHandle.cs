using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Irsensor.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x4)]
    public struct IrCameraHandle
    {
        public byte PlayerNumber;
        public byte DeviceType;
        public ushort Reserved;
    }
}
