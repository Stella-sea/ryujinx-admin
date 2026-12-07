using System;

namespace Ryujinx.Horizon.Kernel.SupervisorCall
{
    [AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
    public class PointerSizedAttribute : Attribute
    {
    }
}
