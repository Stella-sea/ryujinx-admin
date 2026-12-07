namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    public enum FacelineType : byte
    {
        Sharp,
        Rounded,
        SharpRounded,
        SharpRoundedSmall,
        Large,
        LargeRounded,
        SharpSmall,
        Flat,
        Bump,
        Angular,
        FlatRounded,
        AngularSmall,

        Min = Sharp,
        Max = AngularSmall,
    }
}
