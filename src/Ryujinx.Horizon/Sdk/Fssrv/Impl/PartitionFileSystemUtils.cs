using LibHac;
using LibHac.FsSystem;
using LibHac.Tools.Fs;
using LibHac.Tools.FsSystem;
using System.IO;

namespace Ryujinx.Horizon.Sdk.Fssrv.Impl
{
    public static class PartitionFileSystemUtils
    {
        public static LibHac.Fs.Fsa.IFileSystem OpenApplicationFileSystem(string path, VirtualFileSystem fileSystem, bool throwOnFailure = true)
        {
            FileStream file = File.OpenRead(path);

            LibHac.Fs.Fsa.IFileSystem partitionFileSystem;

            if (Path.GetExtension(path).Equals(".xci", System.StringComparison.OrdinalIgnoreCase))
            {
                partitionFileSystem = new Xci(fileSystem.KeySet, file.AsStorage()).OpenPartition(XciPartitionType.Secure);
            }
            else
            {
                PartitionFileSystem pfsTemp = new();
                Result initResult = pfsTemp.Initialize(file.AsStorage());

                if (throwOnFailure)
                {
                    initResult.ThrowIfFailure();
                }
                else if (initResult.IsFailure())
                {
                    return null;
                }

                partitionFileSystem = pfsTemp;
            }

            fileSystem.ImportTickets(partitionFileSystem);

            return partitionFileSystem;
        }
    }
}
