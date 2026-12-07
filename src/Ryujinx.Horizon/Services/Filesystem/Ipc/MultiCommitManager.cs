using LibHac;
using LibHac.Common;
using Ryujinx.Horizon.Sdk.Fssrv;
using Ryujinx.Horizon.Sdk.Fssrv.Sf;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Services.Filesystem.Ipc
{
    partial class MultiCommitManager : IMultiCommitManager, IDisposable // 6.0.0+
    {
        private SharedRef<LibHac.FsSrv.Sf.IMultiCommitManager> _baseCommitManager;

        public MultiCommitManager(ref SharedRef<LibHac.FsSrv.Sf.IMultiCommitManager> baseCommitManager)
        {
            _baseCommitManager = SharedRef<LibHac.FsSrv.Sf.IMultiCommitManager>.CreateMove(ref baseCommitManager);
        }

        [CmifCommand(1)] // 6.0.0+
        // Add(object<nn::fssrv::sf::IFileSystem>)
        public FsResult Add(IFileSystem fileSystem)
        {
            using SharedRef<LibHac.FsSrv.Sf.IFileSystem> fs = fileSystem.GetBaseFileSystem();

            Result result = _baseCommitManager.Get.Add(ref fs.Ref);

            return (FsResult)result.Value;
        }

        [CmifCommand(2)] // 6.0.0+
        // Commit()
        public FsResult Commit()
        {
            Result result = _baseCommitManager.Get.Commit();

            return (FsResult)result.Value;
        }

        public void Dispose()
        {
            _baseCommitManager.Destroy();
        }
    }
}
