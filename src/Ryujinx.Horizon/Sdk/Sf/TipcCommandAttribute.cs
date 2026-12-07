using System;

namespace Ryujinx.Horizon.Sdk.Sf
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    class TipcCommandAttribute : Attribute
    {
        public uint CommandId { get; }

        public TipcCommandAttribute(uint commandId)
        {
            CommandId = commandId + 0x10;
        }
    }
}
