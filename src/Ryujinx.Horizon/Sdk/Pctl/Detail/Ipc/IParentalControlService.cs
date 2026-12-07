using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Pctl.Detail.Ipc
{
    interface IParentalControlService : IServiceObject
    {
        public PctlResult Initialize();
        public PctlResult CheckFreeCommunicationPermission();
        public PctlResult EndFreeCommunication();
        public PctlResult ConfirmStereoVisionPermission();
        public PctlResult IsFreeCommunicationAvailable();
        public PctlResult IsRestrictionEnabled(out bool restrictionEnabled);
        public PctlResult ConfirmStereoVisionRestrictionConfigurable();
        public PctlResult GetStereoVisionRestriction(out bool stereoVisionRestriction);
        public PctlResult SetStereoVisionRestriction(bool stereoVisionRestriction);
        public PctlResult ResetConfirmedStereoVisionPermission();
        public PctlResult IsStereoVisionPermitted(out bool isStereoVisionPermitted);
    }
}
