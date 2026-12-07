using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Fssrv.Sf
{
    interface IMultiCommitManager : IServiceObject // 6.0.0+
    {
        public FsResult Add(IFileSystem fileSystem);
        public FsResult Commit();
    }
}
