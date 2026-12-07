using System;

namespace Ryujinx.Horizon.Kernel.Common
{
    public readonly struct OnScopeExit : IDisposable
    {
        private readonly Action _action;

        public OnScopeExit(Action action)
        {
            _action = action;
        }

        public void Dispose()
        {
            _action();
        }
    }
}
