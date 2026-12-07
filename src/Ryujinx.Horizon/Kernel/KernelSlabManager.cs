using Ryujinx.Common.Memory;

namespace Ryujinx.Horizon.Kernel
{
    public class KernelSlabManager
    {
        public static Array600<nint> KEventBlock;
        public static Array100<nint> KInterruptEventBlock;
        public static Array80<nint> KProccessBlock;
        public static Array700<nint> KThreadBlock;
        public static Array200<nint> KPortBlock;
        public static Array80<nint> KSharedMemoryBlock;
        public static Array200<nint> KTransferMemoryBlock;
        public static Array300<nint> KDeviceAddressSpaceBlock;
        public static Array4<nint> KDebugBlock;
        public static Array800<nint> KSessionBlock;
        public static Array100<nint> KLightSessionBlock;
        public static Array17231<nint> KLinkedListEntryBlock;
        public static Array4000<nint> KLinkedListNodeBlock;
        public static Array20000<nint> KMemoryBlockSystemBlock;
        public static Array10000<nint> KMemoryBlockOtherBlock;
        public static Array167<nint> KTlsPageManagerBlock;
        public static Array7<nint> KManagedPortBlock;
        public static Array704<nint> KDebugEventBlock;
        public static Array1600<nint> KSessionRequestBlock;
        public static Array5<nint> KResourceLimitBlock;
        
        
    }
}
