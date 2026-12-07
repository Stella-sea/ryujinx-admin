using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Irsensor.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 4)]
    public struct PackedFunctionLevel
    {
        public IrSensorFunctionLevel IrSensorFunctionLevel;
    }
}
