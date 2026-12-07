using Ryujinx.Horizon.Sdk.Ldr.Types.Executables;

namespace Ryujinx.Horizon.Sdk.Fssrv.Impl
{
    public interface IModLoader
    {
        void ApplyNroPatches(NroExecutable nro);
        LibHac.Fs.IStorage ApplyRomFsMods(ulong applicationId, LibHac.Fs.IStorage baseStorage);
    }
}
