namespace Ryujinx.Horizon.Services
{
    public interface IService
    {
        public abstract static int ServiceCount { get; }
        public abstract static void RunInternal<T>() where T : ServiceBase, IService, new();
    }
}
