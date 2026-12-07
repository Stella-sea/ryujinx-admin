using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;
using ApplicationId = Ryujinx.Horizon.Sdk.Ncm.Types.ApplicationId;

namespace Ryujinx.Horizon.Sdk.Prepo.Detail.Ipc
{
    interface IPrepoService : IServiceObject
    {
        PrepoResult SaveReportOld(ReadOnlySpan<byte> gameRoomBuffer, ReadOnlySpan<byte> reportBuffer, ulong pid);
        PrepoResult SaveReport(ReadOnlySpan<byte> gameRoomBuffer, ReadOnlySpan<byte> reportBuffer, ulong pid, bool optInCheckEnabled);
        PrepoResult SaveReportWithUserOld(Uid userId, ReadOnlySpan<byte> gameRoomBuffer, ReadOnlySpan<byte> reportBuffer, ulong pid);
        PrepoResult SaveReportWithUser(Uid userId, ReadOnlySpan<byte> gameRoomBuffer, ReadOnlySpan<byte> reportBuffer, ulong pid, bool optInCheckEnabled);
        PrepoResult RequestImmediateTransmission();
        PrepoResult GetTransmissionStatus(out int status);
        PrepoResult GetSystemSessionId(out ulong systemSessionId);
        PrepoResult SaveSystemReport(ReadOnlySpan<byte> gameRoomBuffer, ApplicationId applicationId, ReadOnlySpan<byte> reportBuffer);
        PrepoResult SaveSystemReportWithUser(Uid userId, ReadOnlySpan<byte> gameRoomBuffer, ApplicationId applicationId, ReadOnlySpan<byte> reportBuffer);
        PrepoResult IsUserAgreementCheckEnabled(out bool enabled);
        PrepoResult SetUserAgreementCheckEnabled(bool enabled);
    }
}
