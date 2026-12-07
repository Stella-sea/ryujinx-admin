namespace Ryujinx.Horizon.Results
{
    public static class LibHacResultExtensions
    {
        extension(LibHac.Result libHacResult)
        {
            public Result HorizonResult => ResultExtensions.New((int)libHacResult.Module, (int)libHacResult.Description);
        }
    }
}
