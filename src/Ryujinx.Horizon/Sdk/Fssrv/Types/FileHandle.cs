
namespace Ryujinx.Horizon.Sdk.Fssrv.Types
{
    public readonly struct FileHandle
    {
        public object Value { get; }

        public FileHandle(object value)
        {
            Value = value;
        }
    }
}
