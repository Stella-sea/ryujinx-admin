using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Applet;
using Ryujinx.Horizon.Sdk.Nfc;
using Ryujinx.Horizon.Sdk.Nfc.Detail;
using Ryujinx.Horizon.Sdk.Nfc.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.Nfc.Ipc.Nfc
{
    partial class User : IUser
    {
        protected readonly NfcPermissionLevel PermissionLevel;
        protected State State;

        public User(NfcPermissionLevel permissionLevel = NfcPermissionLevel.User)
        {
            PermissionLevel = permissionLevel;
            State = State.NonInitialized;
        }

        [CmifCommand(0)]
        [CmifCommand(400)] // 4.0.0+
        // Initialize(u64, u64, pid, buffer<unknown, 5>)
        public NfcResult Initialize(
            AppletResourceUserId uid, 
            ulong pid, 
            ulong pidPlaceholder,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<RequiredMcuVersionData> requiredMcuVersionData)
        {
            State = State.Initialized;

            Logger.Stub?.PrintStub(LogClass.ServiceNfc, new { _permissionLevel = PermissionLevel });

            return NfcResult.Success;
        }

        [CmifCommand(1)]
        [CmifCommand(401)] // 4.0.0+
        // Finalize()
        public NfcResult Finalize()
        {
            State = State.NonInitialized;

            Logger.Stub?.PrintStub(LogClass.ServiceNfc, new { _permissionLevel = PermissionLevel });

            return NfcResult.Success;
        }

        [CmifCommand(2)]
        [CmifCommand(402)] // 4.0.0+
        // GetState() -> u32
        public NfcResult GetState(out State state)
        {
            state = State;

            return NfcResult.Success;
        }

        [CmifCommand(3)]
        [CmifCommand(403)] // 4.0.0+
        // IsNfcEnabled() -> b8
        public NfcResult IsNfcEnabled(out bool isNfcEnabled)
        {
            // NOTE: Write false value here could make nfp service not called.
            isNfcEnabled = true;

            Logger.Stub?.PrintStub(LogClass.ServiceNfc, new { _permissionLevel = PermissionLevel });

            return NfcResult.Success;
        }
    }
}
