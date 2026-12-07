using LibHac;
using LibHac.Common;
using LibHac.Fs;
using LibHac.FsSrv.FsCreator;

namespace Ryujinx.Horizon.Sdk.Fssrv.Impl
{
    public class EncryptedFileSystemCreator : IEncryptedFileSystemCreator
    {
        public Result Create(ref SharedRef<LibHac.Fs.Fsa.IFileSystem> outEncryptedFileSystem,
            ref readonly SharedRef<LibHac.Fs.Fsa.IFileSystem> baseFileSystem, IEncryptedFileSystemCreator.KeyId idIndex,
            in EncryptionSeed encryptionSeed)
        {
            if (idIndex is < IEncryptedFileSystemCreator.KeyId.Save or > IEncryptedFileSystemCreator.KeyId.CustomStorage)
            {
                return ResultFs.InvalidArgument.Log();
            }

            // TODO: Reenable when AesXtsFileSystem is fixed.
            outEncryptedFileSystem = SharedRef<LibHac.Fs.Fsa.IFileSystem>.CreateMove(ref baseFileSystem.Ref);

            return Result.Success;
        }
    }
}
