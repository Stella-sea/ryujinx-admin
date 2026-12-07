using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Ro.Detail
{
    interface IRoInterface : IServiceObject
    {
        public RoResult LoadNro(
            ulong pid,
            ulong pidPlaceholder,
            ulong nroHeapAddress,
            ulong nroSize,
            ulong bssHeapAddress,
            ulong bssSize,
            out ulong nroMappedAddress);
        
        public RoResult UnloadNro(
            ulong pid,
            ulong pidPlaceholder,
            ulong nroMappedAddress);
        
        public RoResult LoadNrr(
            ulong pid,
            ulong pidPlaceholder,
            ulong nrrAddress,
            ulong nrrSize);
        
        public RoResult UnloadNrr(
            ulong pid,
            ulong pidPlaceholder,
            ulong nrrHeapAddress);
        
        public RoResult Initialize(
            ulong pid,
            ulong pidPlaceholder,
            int processHandle);
        
        public RoResult LoadNrr2(
            ulong pid,
            ulong pidPlaceholder,
            ulong nrrAddress,
            ulong nrrSize,
            int processHandle);
    }
}
