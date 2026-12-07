using MsgPack;
using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Ncm.Types;

namespace Ryujinx.Horizon.Sdk.Prepo.Types
{
    public struct PlayReport
    {
        public PlayReportKind Kind { get; init; }
        public string Room { get; init; }
        public MessagePackObject ReportData { get; init; }

        public ApplicationId? AppId;
        public ulong? Pid;
        public uint Version;
        public Uid? UserId;
    }

    public enum PlayReportKind
    {
        Normal,
        System,
    }
}
