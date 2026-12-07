using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using Ryujinx.Horizon.Sdk.Timesrv;
using Ryujinx.Horizon.Sdk.Timesrv.Clock.Types;
using Ryujinx.Horizon.Services.Glue;
using Ryujinx.Horizon.Services.Hid;
using Ryujinx.Horizon.Services.Pcv.Rtc.Ipc;
using Ryujinx.Horizon.Services.Psc.Hshl;
using Ryujinx.Horizon.Services.Psc.Ins;
using Ryujinx.Horizon.Services.Psc.Ovln;
using Ryujinx.Horizon.Services.Psc.Psc;
using Ryujinx.Horizon.Services.Psc.Srepo;
using Ryujinx.Horizon.Services.Psc.Time;
using System;

namespace Ryujinx.Horizon.Services.Psc
{
    public sealed class PscService : BootServiceBase, IService, IDisposable
    {
        public const int TimeSize = 0x1000;
        const ulong TimePaOffset = HidService.HidSize + GlueService.FontSize + HidService.IrSensorSize;
        
        public static int ServiceCount => 6;
        
        private static HshlIpcServer _hshlServer;
        private static InsIpcServer _insServer;
        private static OvlnIpcServer _ovlnServer;
        private static PscIpcServer _pscServer;
        private static SrepoIpcServer _srepoServer;
        private static TimeIpcServer _timeServer;
        
        public static TimeManager TimeManager;
        
        protected override void Run()
        {
            ulong timePa = Device.Current.System.MemoryManager.MemoryRegions[(int)MemoryRegion.NvServices].Address + TimePaOffset;
            TimeManager = new TimeManager(timePa);
            
            // We hardcode a clock source id to avoid it changing between each start.
            // TODO: use set:sys (and get external clock source id from settings)
            // TODO: use "time!standard_steady_clock_rtc_update_interval_minutes" and implement a worker thread to be accurate.
            UInt128 clockSourceId = new(0x36a0328702ce8bc1, 0x1608eaba02333284);
            RtcManager.GetExternalRtcValue(out ulong rtcValue);

            // We assume the rtc is system time.
            TimeSpanType systemTime = TimeSpanType.FromSeconds((long)rtcValue);

            // Configure and setup internal offset
            TimeSpanType internalOffset = TimeSpanType.FromSeconds(Device.Current.Config.SystemTimeOffset);

            TimeSpanType systemTimeOffset = new(systemTime.NanoSeconds + internalOffset.NanoSeconds);

            if (systemTime.IsDaylightSavingTime() && !systemTimeOffset.IsDaylightSavingTime())
            {
                internalOffset = internalOffset.AddSeconds(3600L);
            }
            else if (!systemTime.IsDaylightSavingTime() && systemTimeOffset.IsDaylightSavingTime())
            {
                internalOffset = internalOffset.AddSeconds(-3600L);
            }

            systemTime = new TimeSpanType(systemTime.NanoSeconds + internalOffset.NanoSeconds);

            // First init the standard steady clock
            TimeManager.SetupStandardSteadyClock(clockSourceId, TimeSpanType.Zero, TimeSpanType.Zero, TimeSpanType.Zero, false);
            TimeManager.SetupStandardLocalSystemClock(new SystemClockContext(), systemTime.ToSeconds());
            TimeManager.StandardLocalSystemClock.GetClockContext(out SystemClockContext localSytemClockContext);

            if (NxSettings.Settings.TryGetValue("time!standard_network_clock_sufficient_accuracy_minutes", out object standardNetworkClockSufficientAccuracyMinutes))
            {
                TimeSpanType standardNetworkClockSufficientAccuracy = new((int)standardNetworkClockSufficientAccuracyMinutes * 60000000000);

                // The network system clock needs a valid system clock, as such we setup this system clock using the local system clock.
                TimeManager.SetupStandardNetworkSystemClock(localSytemClockContext, standardNetworkClockSufficientAccuracy);
            }

            TimeManager.SetupStandardUserSystemClock(true, localSytemClockContext.SteadyTimePoint);

            // FIXME: TimeZone should be init here but it's actually done in ContentManager

            TimeManager.SetupEphemeralNetworkSystemClock();
            
            _hshlServer = IpcServer.Create<HshlIpcServer>(this);
            _insServer = IpcServer.Create<InsIpcServer>(this);
            _ovlnServer = IpcServer.Create<OvlnIpcServer>(this);
            _pscServer = IpcServer.Create<PscIpcServer>(this);
            _srepoServer = IpcServer.Create<SrepoIpcServer>(this);
            _timeServer = IpcServer.Create<TimeIpcServer>(this);
        }

        protected override void Shutdown()
        {
            _hshlServer.Stop();
            _insServer.Stop();
            _ovlnServer.Stop();
            _pscServer.Stop();
            _srepoServer.Stop();
            _timeServer.Stop();
        }

        public void Dispose()
        {
            TimeManager = null;
        }
    }
}
