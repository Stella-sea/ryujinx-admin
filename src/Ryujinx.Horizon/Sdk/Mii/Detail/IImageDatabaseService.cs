using Ryujinx.Horizon.Sdk.Sf;

namespace Ryujinx.Horizon.Sdk.Mii.Detail
{
    interface IImageDatabaseService : IServiceObject
    {
        public MiiResult Initialize(bool useHardcodedData, out bool isDirty);
        public MiiResult GetCount(out int count);
    }
}
