using Ryujinx.Horizon.Sdk.Hid.Types.Npad;
using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Xcd.Types;

namespace Ryujinx.Horizon.Sdk.Nfc.Types
{
    public class NfcDevice
    {
        internal SystemEventType ActivateEvent;
        internal SystemEventType DeactivateEvent;

        public void SignalActivate() => Os.SignalSystemEvent(ref ActivateEvent);
        public void SignalDeactivate() => Os.SignalSystemEvent(ref DeactivateEvent);

        public NfpDeviceState State;

        public DeviceHandle Handle;
        public NpadIdType NpadIdType;
        
        public byte[] Data;
        
        public string AmiiboId;

        public bool UseRandomUuid;
    }
}
