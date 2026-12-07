using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Nfc.Detail
{
    interface IUser : IServiceObject
    {
        public NfcResult Initialize(
            AppletResourceUserId uid, 
            ulong pid, 
            ulong pidPlaceholder,
            Span<RequiredMcuVersionData> requiredMcuVersionData);
        
        public NfcResult Finalize();
        public NfcResult GetState(out State state);
        public NfcResult IsNfcEnabled(out bool isNfcEnabled);
    }
}
