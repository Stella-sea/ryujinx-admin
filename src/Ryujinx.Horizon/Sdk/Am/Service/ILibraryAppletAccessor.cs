using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface ILibraryAppletAccessor : IServiceObject
    {
        public AmResult GetAppletStateChangedEvent(out int eventHandle);
        public AmResult Start();
        public AmResult RequestExit();
        public AmResult GetResult();
        public AmResult PresetLibraryAppletGpuTimeSliceZero();
        public AmResult Unknown90(ulong unknown0, ulong unknown1, ulong unknown2, ulong unknown3);
        public AmResult PushInData(IStorage storage);
        public AmResult PopOutData(out IStorage storage);
        public AmResult PushInteractiveInData(IStorage storage);
        public AmResult PopInteractiveOutData(out IStorage storage);
        public AmResult GetPopOutDataEvent(out int eventHandle);
        public AmResult GetPopInteractiveOutDataEvent(out int eventHandle);
        public AmResult NeedsToExitProcess(out bool needsToExit);
        public AmResult RequestForAppletToGetForeground(out ulong unknown);
        public AmResult GetIndirectLayerConsumerHandle(ulong pid, ulong pidPlaceholder, out ulong indirectHandle);
    }
}
