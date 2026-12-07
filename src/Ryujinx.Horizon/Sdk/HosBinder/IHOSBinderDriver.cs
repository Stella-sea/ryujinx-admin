using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Visrv;
using System;

namespace Ryujinx.Horizon.Sdk.HosBinder
{
    interface IHOSBinderDriver : IServiceObject
    {
        public ViResult TransactParcel(
            int binderId,
            uint code,
            uint flags,
            Span<byte> input,
            Span<byte> reply);
        
        public ViResult AdjustRefcount(int binderId, int addVal, int type);
        public ViResult GetNativeHandle(int binderId, uint typeId, out int handle);
        
        public ViResult TransactParcelAuto(
            int binderId,
            uint code,
            uint flags,
            Span<byte> input,
            Span<byte> reply);
    }
}
