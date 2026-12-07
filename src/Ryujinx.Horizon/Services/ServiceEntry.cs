using System;

namespace Ryujinx.Horizon.Services
{
    public readonly struct ServiceEntry
    {
        private readonly Action _entrypoint;
        public readonly string Name;

        internal ServiceEntry(Action entrypoint, string name)
        {
            _entrypoint = entrypoint;
            Name = name;
        }

        public void Start()
        {
            _entrypoint();
        }
    }
}
