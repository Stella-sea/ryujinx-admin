using Ryujinx.Horizon.Sdk.Hid.Types.SharedMemory.Npad;

namespace Ryujinx.HLE.UI.Input
{
    delegate void NpadButtonHandler(int npadIndex, NpadButton button);
}
