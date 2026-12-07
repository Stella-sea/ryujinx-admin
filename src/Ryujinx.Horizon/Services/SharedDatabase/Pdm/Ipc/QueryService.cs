using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Pdm;
using Ryujinx.Horizon.Sdk.Pdm.Detail;
using Ryujinx.Horizon.Sdk.Pdm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.SharedDatabase.Pdm.Ipc
{
    partial class QueryService : IQueryService
    {
        [CmifCommand(18)] // 5.0.0+
        // QueryApplicationPlayStatisticsForSystem(buffer<bytes, 5> title_id_list) -> (buffer<bytes, 6> entries, s32 entries_count)
        public PdmResult QueryApplicationPlayStatisticsForSystem(
            bool flag,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<ulong> titleIdList,
            out int entryCount,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationPlayStatistics> entries)
        {
            return QueryPlayStatisticsManager.GetPlayStatistics(
                flag,
                titleIdList,
                out entryCount,
                entries);
        }

        [CmifCommand(19)] // 6.0.0+
        // QueryApplicationPlayStatisticsByUserAccountIdForSystem(nn::account::Uid, buffer<bytes, 5> title_id_list) -> (buffer<bytes, 6> entries, s32 entries_count)
        public PdmResult QueryApplicationPlayStatisticsByUserAccountIdForSystem(
            bool flag,
            Uid userId,
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<ulong> titleIdList,
            out int entryCount,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<ApplicationPlayStatistics> entries)
        {
            return QueryPlayStatisticsManager.GetPlayStatistics(
                flag,
                titleIdList,
                out entryCount,
                entries,
                userId);
        }
    }
}
