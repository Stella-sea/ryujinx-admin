namespace Ryujinx.Horizon.Sdk.HosBinder.Types
{
    public interface IFlattenable
    {
        uint GetFlattenedSize();

        uint GetFdCount();

        void Flatten(Parcel parcel);

        void Unflatten(Parcel parcel);
    }
}
