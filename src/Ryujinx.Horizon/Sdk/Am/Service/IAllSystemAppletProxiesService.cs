using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Am.Service
{
    interface IAllSystemAppletProxiesService : IServiceObject
    {
        public AmResult OpenSystemAppletProxy(
            ulong pid, 
            ulong pidPlaceholder, 
            int handle,
            out ISystemAppletProxy systemAppletProxy);
        
        public AmResult OpenLibraryAppletProxy(
            ulong pid,
            ulong pidPlaceholder,
            int handle,
            out ILibraryAppletProxy libraryAppletProxy);
        
        public AmResult OpenSystemApplicationProxy(
            ulong pid,
            ulong pidPlaceholder,
            int handle,
            out IApplicationProxy applicationProxy);
    }
}
