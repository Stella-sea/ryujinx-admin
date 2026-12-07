namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    public enum FacelineWrinkle : byte
    {
        None,
        TearTroughs,
        FacialPain,
        Cheeks,
        Folds,
        UnderTheEyes,
        SplitChin,
        Chin,
        BrowDroop,
        MouthFrown,
        CrowsFeet,
        FoldsCrowsFrown,

        Min = None,
        Max = FoldsCrowsFrown,
    }
}
