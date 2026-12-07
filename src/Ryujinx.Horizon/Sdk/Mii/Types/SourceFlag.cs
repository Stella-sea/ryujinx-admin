using System;

namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    [Flags]
    public enum SourceFlag
    {
        Database = 1 << Source.Database,
        Default = 1 << Source.Default,
        All = Database | Default,
    }
}
