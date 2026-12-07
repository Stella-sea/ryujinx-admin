using Ryujinx.Horizon.Results;
using System;
using System.Collections.Generic;

namespace Ryujinx.Horizon.Sdk.Sf.Cmif
{
    class ServiceDispatchTable : ServiceDispatchTableBase
    {
        private readonly string _objectName;
        private readonly IReadOnlyDictionary<int, CommandHandler> _cmifEntries;
        private readonly IReadOnlyDictionary<int, CommandHandler> _tipcEntries;

        public ServiceDispatchTable(string objectName, (IReadOnlyDictionary<int, CommandHandler>, IReadOnlyDictionary<int, CommandHandler>) entries)
        {
            _objectName = objectName;
            _cmifEntries = entries.Item1;
            _tipcEntries = entries.Item2;
        }

        public override Result ProcessMessage(ref ServiceDispatchContext context, ReadOnlySpan<byte> inRawData)
        {
            return ProcessMessageImpl(ref context, inRawData, _cmifEntries, _objectName);
        }
        
        public override Result ProcessTipcMessage(ref ServiceDispatchContext context, int commandId, ReadOnlySpan<byte> inRawData)
        {
            _tipcEntries.TryGetValue(commandId, out CommandHandler handler);
            return ProcessTipcMessageImpl(ref context, inRawData, handler, commandId, _objectName);
        }

        public static ServiceDispatchTableBase Create(IServiceObject instance)
        {
            if (instance is DomainServiceObject)
            {
                return new DomainServiceObjectDispatchTable();
            }

            return new ServiceDispatchTable(instance.GetType().Name, instance.GetCommandHandlers());
        }
    }
}
