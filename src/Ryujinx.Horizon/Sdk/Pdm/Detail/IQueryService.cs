using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Pdm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Pdm.Detail
{
    interface IQueryService : IServiceObject
    {
        public PdmResult QueryApplicationPlayStatisticsForSystem(
            bool flag,
            Span<ulong> titleIdList,
            out int entryCount,
            Span<ApplicationPlayStatistics> entries);

        public PdmResult QueryApplicationPlayStatisticsByUserAccountIdForSystem(
            bool flag,
            Uid userId,
            Span<ulong> titleIdList,
            out int entryCount,
            Span<ApplicationPlayStatistics> entries);
    }
}
