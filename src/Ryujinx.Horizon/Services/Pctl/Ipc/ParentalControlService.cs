using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Arp.Types;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Pctl;
using Ryujinx.Horizon.Sdk.Pctl.Detail.Ipc;
using Ryujinx.Horizon.Sdk.Sf;
using static Ryujinx.Horizon.Sdk.Ns.Types.ApplicationControlProperty;

namespace Ryujinx.Horizon.Services.Pctl.Ipc
{
    partial class ParentalControlService : IParentalControlService
    {
        private readonly ulong _pid;
        private readonly int _permissionFlag;
        private ApplicationId _titleId;
        private ParentalControlFlagValue _parentalControlFlag;
#pragma warning disable IDE0052, CS0414 // Remove unread private member
        private int[] _ratingAge;

        // TODO: Find where they are set.
        private readonly bool _restrictionEnabled = false;
        private readonly bool _featuresRestriction = false;
        private bool _freeCommunicationEnabled = false;
        private readonly bool _stereoVisionRestrictionConfigurable = true;
        private bool _stereoVisionRestriction = false;
#pragma warning restore IDE0052, CS0414

        public ParentalControlService(ulong pid, bool withInitialize, int permissionFlag)
        {
            _pid = pid;
            _permissionFlag = permissionFlag;

            if (withInitialize)
            {
                Initialize();
            }
        }

        [CmifCommand(1)] // 4.0.0+
        // Initialize()
        public PctlResult Initialize()
        {
            if ((_permissionFlag & 0x8001) == 0)
            {
                return PctlResult.PermissionDenied;
            }

            PctlResult resultCode = PctlResult.InvalidPid;

            if (_pid != 0)
            {
                if ((_permissionFlag & 0x40) == 0)
                {
                    ApplicationLaunchProperty applicationLaunchProperty = default;
                    
                    using ArpApi arp = new();
                    
                    Result result = arp.GetApplicationInstanceId(out ulong applicationInstanceId, _pid);

                    if (result == Result.Success)
                    {
                        arp.GetApplicationLaunchProperty(out applicationLaunchProperty, applicationInstanceId);
                    }

                    if (applicationLaunchProperty.ApplicationId != default)
                    {
                        _titleId = applicationLaunchProperty.ApplicationId;
                        
                        ApplicationControlProperty applicationControlProperty = default;
                        
                        arp.GetApplicationControlProperty(out applicationControlProperty, applicationInstanceId).AbortOnFailure();

                        // TODO: Call nn::arp::GetApplicationControlProperty here when implemented, if it return ResultCode.Success we assign fields.
                        _ratingAge = new int[applicationControlProperty.RatingAge.Length];

                        for (int i = 0; i < _ratingAge.Length; i++)
                        {
                            _ratingAge[i] = System.Convert.ToInt32(applicationControlProperty.RatingAge[i]);
                        }

                        _parentalControlFlag = applicationControlProperty.ParentalControlFlag;
                    }
                }

                if (_titleId != default)
                {
                    // TODO: Service store some private fields in another object.

                    if ((_permissionFlag & 0x8040) == 0)
                    {
                        // TODO: Service store TitleId and FreeCommunicationEnabled in another object.
                        //       When it's done it signal an event in this object.
                        Logger.Stub?.PrintStub(LogClass.ServicePctl);
                    }
                }

                resultCode = PctlResult.Success;
            }

            return resultCode;
        }

        [CmifCommand(1001)]
        // CheckFreeCommunicationPermission()
        public PctlResult CheckFreeCommunicationPermission()
        {
            if (_parentalControlFlag == ParentalControlFlagValue.FreeCommunication && _restrictionEnabled)
            {
                // TODO: It seems to checks if an entry exists in the FreeCommunicationApplicationList using the TitleId.
                //       Then it returns FreeCommunicationDisabled if the entry doesn't exist.

                return PctlResult.FreeCommunicationDisabled;
            }

            _freeCommunicationEnabled = true;

            Logger.Stub?.PrintStub(LogClass.ServicePctl);

            return PctlResult.Success;
        }

        [CmifCommand(1017)] // 10.0.0+
        // EndFreeCommunication()
        public PctlResult EndFreeCommunication()
        {
            _freeCommunicationEnabled = false;

            return PctlResult.Success;
        }

        [CmifCommand(1013)] // 4.0.0+
        // ConfirmStereoVisionPermission()
        public PctlResult ConfirmStereoVisionPermission()
        {
            return IsStereoVisionPermittedImpl();
        }

        [CmifCommand(1018)]
        // IsFreeCommunicationAvailable()
        public PctlResult IsFreeCommunicationAvailable()
        {
            if (_parentalControlFlag == ParentalControlFlagValue.FreeCommunication && _restrictionEnabled)
            {
                // TODO: It seems to checks if an entry exists in the FreeCommunicationApplicationList using the TitleId.
                //       Then it returns FreeCommunicationDisabled if the entry doesn't exist.

                return PctlResult.FreeCommunicationDisabled;
            }

            Logger.Stub?.PrintStub(LogClass.ServicePctl);

            return PctlResult.Success;
        }

        [CmifCommand(1031)]
        // IsRestrictionEnabled() -> b8
        public PctlResult IsRestrictionEnabled(out bool restrictionEnabled)
        {
            restrictionEnabled = false;
            
            if ((_permissionFlag & 0x140) == 0)
            {
                return PctlResult.PermissionDenied;
            }

            restrictionEnabled = _restrictionEnabled;

            return PctlResult.Success;
        }

        [CmifCommand(1061)] // 4.0.0+
        // ConfirmStereoVisionRestrictionConfigurable()
        public PctlResult ConfirmStereoVisionRestrictionConfigurable()
        {
            if ((_permissionFlag & 2) == 0)
            {
                return PctlResult.PermissionDenied;
            }

            if (_stereoVisionRestrictionConfigurable)
            {
                return PctlResult.Success;
            }
            else
            {
                return PctlResult.StereoVisionRestrictionConfigurableDisabled;
            }
        }

        [CmifCommand(1062)] // 4.0.0+
        // GetStereoVisionRestriction() -> bool
        public PctlResult GetStereoVisionRestriction(out bool stereoVisionRestriction)
        {
            stereoVisionRestriction = false;
            
            if ((_permissionFlag & 0x200) == 0)
            {
                return PctlResult.PermissionDenied;
            }

            if (_stereoVisionRestrictionConfigurable)
            {
                stereoVisionRestriction = _stereoVisionRestriction;
            }

            return PctlResult.Success;
        }

        [CmifCommand(1063)] // 4.0.0+
        // SetStereoVisionRestriction(bool)
        public PctlResult SetStereoVisionRestriction(bool stereoVisionRestriction)
        {
            if ((_permissionFlag & 0x200) == 0)
            {
                return PctlResult.PermissionDenied;
            }

            if (!_featuresRestriction)
            {
                if (_stereoVisionRestrictionConfigurable)
                {
                    _stereoVisionRestriction = stereoVisionRestriction;

                    // TODO: It signals an internal event of service. We have to determine where this event is used.
                }
            }

            return PctlResult.Success;
        }

        [CmifCommand(1064)] // 5.0.0+
        // ResetConfirmedStereoVisionPermission()
        public PctlResult ResetConfirmedStereoVisionPermission()
        {
            return PctlResult.Success;
        }

        [CmifCommand(1065)] // 5.0.0+
        // IsStereoVisionPermitted() -> bool
        public PctlResult IsStereoVisionPermitted(out bool isStereoVisionPermitted)
        {
            isStereoVisionPermitted = false;

            PctlResult resultCode = IsStereoVisionPermittedImpl();

            if (resultCode == PctlResult.Success)
            {
                isStereoVisionPermitted = true;
            }

            return resultCode;
        }

        private PctlResult IsStereoVisionPermittedImpl()
        {
            /*
                // TODO: Application Exemptions are read from file "appExemptions.dat" in the service savedata.
                //       Since we don't support the pctl savedata for now, this can be implemented later.

                if (appExemption)
                {
                    return ResultCode.Success;
                }
            */

            if (_stereoVisionRestrictionConfigurable && _stereoVisionRestriction)
            {
                return PctlResult.StereoVisionDenied;
            }
            else
            {
                return PctlResult.Success;
            }
        }
    }
}
