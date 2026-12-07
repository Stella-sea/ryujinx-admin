using Ryujinx.Horizon.Results;
using Ryujinx.Horizon.Sdk.OsTypes;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using System;

namespace Ryujinx.Horizon.Sdk.Timesrv.Clock
{
    public class StandardUserSystemClockCore : SystemClockCore
    {
        private readonly StandardLocalSystemClockCore _localSystemClockCore;
        private readonly StandardNetworkSystemClockCore _networkSystemClockCore;
        private bool _autoCorrectionEnabled;
        private SteadyClockTimePoint _autoCorrectionTime;
        private SystemEventType _autoCorrectionEvent;

        public StandardUserSystemClockCore(StandardLocalSystemClockCore localSystemClockCore, StandardNetworkSystemClockCore networkSystemClockCore) : base(localSystemClockCore.GetSteadyClockCore())
        {
            _localSystemClockCore = localSystemClockCore;
            _networkSystemClockCore = networkSystemClockCore;
            _autoCorrectionEnabled = false;
            _autoCorrectionTime = SteadyClockTimePoint.GetRandom();
        }

        protected override TimeResult Flush(SystemClockContext context)
        {
            // As UserSystemClock isn't a real system clock, this shouldn't happens.
            throw new NotImplementedException();
        }

        public override TimeResult GetClockContext(out SystemClockContext context)
        {
            TimeResult result = ApplyAutomaticCorrection(false);

            context = new SystemClockContext();

            if (result == TimeResult.Success)
            {
                return _localSystemClockCore.GetClockContext(out context);
            }

            return result;
        }

        public override TimeResult SetClockContext(SystemClockContext context)
        {
            return TimeResult.NotImplemented;
        }

        private TimeResult ApplyAutomaticCorrection(bool autoCorrectionEnabled)
        {
            TimeResult result = TimeResult.Success;

            if (_autoCorrectionEnabled != autoCorrectionEnabled && _networkSystemClockCore.IsClockSetup())
            {
                result = _networkSystemClockCore.GetClockContext(out SystemClockContext context);

                if (result == TimeResult.Success)
                {
                    _localSystemClockCore.SetClockContext(context);
                }
            }

            return result;
        }

        internal void CreateAutomaticCorrectionEvent()
        {
            Os.CreateSystemEvent(out _autoCorrectionEvent, EventClearMode.ManualClear, interProcess: true).AbortOnFailure();
        }

        internal void DestroyAutomaticCorrectionEvent()
        {
            Os.DestroySystemEvent(ref _autoCorrectionEvent);
        }

        public TimeResult SetAutomaticCorrectionEnabled(bool autoCorrectionEnabled)
        {
            TimeResult result = ApplyAutomaticCorrection(autoCorrectionEnabled);

            if (result == TimeResult.Success)
            {
                _autoCorrectionEnabled = autoCorrectionEnabled;
            }

            return result;
        }

        public bool IsAutomaticCorrectionEnabled()
        {
            return _autoCorrectionEnabled;
        }

        public int GetAutomaticCorrectionReadableEventHandle()
        {
            return Os.GetReadableHandleOfSystemEvent(ref _autoCorrectionEvent);
        }

        public void SetAutomaticCorrectionUpdatedTime(SteadyClockTimePoint steadyClockTimePoint)
        {
            _autoCorrectionTime = steadyClockTimePoint;
        }

        public SteadyClockTimePoint GetAutomaticCorrectionUpdatedTime()
        {
            return _autoCorrectionTime;
        }

        public void SignalAutomaticCorrectionEvent()
        {
            Os.SignalSystemEvent(ref _autoCorrectionEvent);
        }
    }
}
