using Ryujinx.Horizon.Results;
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Sf.Cmif
{
    class DomainServiceObjectDispatchTable : ServiceDispatchTableBase
    {
        public override Result ProcessMessage(ref ServiceDispatchContext context, ReadOnlySpan<byte> inRawData)
        {
            return ProcessMessageImpl(ref context, ((DomainServiceObject)context.ServiceObject).GetServerDomain(), inRawData);
        }

        public override Result ProcessTipcMessage(ref ServiceDispatchContext context, int commandId, ReadOnlySpan<byte> inRawData)
        {
            throw new NotImplementedException(); // TIPC doesn't support domains
        }


        private static Result ProcessMessageImpl(ref ServiceDispatchContext context, ServerDomainBase domain, ReadOnlySpan<byte> inRawData)
        {
            if (inRawData.Length < Unsafe.SizeOf<CmifDomainInHeader>())
            {
                return (Result)CmifResult.InvalidHeaderSize;
            }

            CmifDomainInHeader inHeader = MemoryMarshal.Cast<byte, CmifDomainInHeader>(inRawData)[0];

            ReadOnlySpan<byte> inDomainRawData = inRawData[Unsafe.SizeOf<CmifDomainInHeader>()..];

            int targetObjectId = inHeader.ObjectId;

            switch (inHeader.Type)
            {
                case CmifDomainRequestType.SendMessage:
                    ServiceObjectHolder targetObject = domain.GetObject(targetObjectId);
                    if (targetObject == null)
                    {
                        return (Result)CmifResult.TargetNotFound;
                    }

                    if (inHeader.DataSize + inHeader.ObjectsCount * sizeof(int) > inDomainRawData.Length)
                    {
                        return (Result)CmifResult.InvalidHeaderSize;
                    }
                    
                    ReadOnlySpan<int> inObjectIds =  MemoryMarshal.Cast<byte, int>(inDomainRawData[inHeader.DataSize..])[..inHeader.ObjectsCount];

                    ReadOnlySpan<byte> inMessageRawData = inDomainRawData[..inHeader.DataSize];

                    if (inHeader.ObjectsCount > DomainServiceObjectProcessor.MaximumObjects)
                    {
                        return (Result)CmifResult.InvalidInObjectsCount;
                    }

                    DomainServiceObjectProcessor domainProcessor = new(domain, inObjectIds.ToArray());

                    if (context.Processor == null)
                    {
                        context.Processor = domainProcessor;
                    }
                    else
                    {
                        context.Processor.SetImplementationProcessor(domainProcessor);
                    }

                    context.ServiceObject = targetObject.ServiceObject;

                    return targetObject.ProcessMessage(ref context, inMessageRawData);

                case CmifDomainRequestType.Close:
                    domain.UnregisterObject(targetObjectId);
                    return Result.Success;

                default:
                    return (Result)CmifResult.InvalidInHeader;
            }
        }
    }
}
