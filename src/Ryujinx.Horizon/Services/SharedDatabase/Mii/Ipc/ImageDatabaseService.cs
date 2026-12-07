using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Mii;
using Ryujinx.Horizon.Sdk.Mii.Detail;
using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Services.SharedDatabase.Mii.Ipc
{
    partial class ImageDatabaseService : IImageDatabaseService
    {
        private int _imageCount;
        private bool _isDirty;

        [CmifCommand(0)]
        // Initialize(b8) -> b8
        public MiiResult Initialize(bool useHardcodedData, out bool isDirty)
        {
            // TODO: Service uses MiiImage:/database.dat if useHardcodedData is true, seems to use hardcoded data if false.

            _imageCount = 0;
            _isDirty = false;

            isDirty = _isDirty;

            Logger.Stub?.PrintStub(LogClass.ServiceMii, new { useHardcodedData });

            return MiiResult.Success;
        }

        [CmifCommand(11)]
        // GetCount() -> u32
        public MiiResult GetCount(out int count)
        {
            count = _imageCount;

            Logger.Stub?.PrintStub(LogClass.ServiceMii);

            return MiiResult.Success;
        }
    }
}
