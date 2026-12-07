using System.Collections.Generic;

namespace Ryujinx.Horizon.Sdk.Sf
{
    public interface IServiceObject
    {
        (IReadOnlyDictionary<int, CommandHandler>, IReadOnlyDictionary<int, CommandHandler>) GetCommandHandlers();
    }
}
