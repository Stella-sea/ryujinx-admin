using Ryujinx.Horizon.Sdk.Account.Types;
using Ryujinx.Horizon.Sdk.Am;
using Ryujinx.Horizon.Sdk.Arp;
using Ryujinx.Horizon.Sdk.Ns.Types;
using Ryujinx.Horizon.Sdk.Pdm.Types;
using Ryujinx.Horizon.Services.Account;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Ryujinx.Horizon.Sdk.Pdm
{
    public static class QueryPlayStatisticsManager
    {
        private static readonly Dictionary<Uid, ApplicationPlayStatistics> _applicationPlayStatistics = new();

        public static PdmResult GetPlayStatistics(
            bool flag,
            Span<ulong> titleIdList,
            out int entryCount,
            Span<ApplicationPlayStatistics> entries, 
            Uid userId = default)
        {
            entryCount = 0;
            
            if (userId != default)
            {
                if (!AccountService.AccountManager.TryGetUser(userId, out _))
                {
                    return PdmResult.UserNotFound;
                }
            }
            
            using ArpApi arp = new();
            arp.GetApplicationInstanceId(out ulong applicationInstanceId, Horizon.GetCurrentProcess().Pid);
            arp.GetApplicationControlProperty(out ApplicationControlProperty applicationControlProperty, applicationInstanceId);
            
            ApplicationControlProperty.PlayLogQueryCapabilityValue queryCapability = applicationControlProperty.PlayLogQueryCapability;

            if (queryCapability == ApplicationControlProperty.PlayLogQueryCapabilityValue.WhiteList)
            {
                // Check if input title ids are in the whitelist.
                foreach (ulong titleId in titleIdList)
                {
                    if (!applicationControlProperty.PlayLogQueryableApplicationId.AsSpan().Contains(titleId))
                    {
                        return (PdmResult)AmResult.ObjectInvalid;
                    }
                }
            }

            ulong[] titleIds = titleIdList.ToArray();

            entries.Fill(default);

            // Return ResultCode.ServiceUnavailable if data is locked by another process.
            KeyValuePair<Uid, ApplicationPlayStatistics>[] filteredApplicationPlayStatistics = _applicationPlayStatistics.ToArray();

            if (queryCapability == ApplicationControlProperty.PlayLogQueryCapabilityValue.None)
            {
                filteredApplicationPlayStatistics = filteredApplicationPlayStatistics.Where(kv => kv.Value.TitleId == Horizon.GetCurrentProcess().TitleId).ToArray();
            }
            else // PlayLogQueryCapability.All
            {
                filteredApplicationPlayStatistics = filteredApplicationPlayStatistics.Where(kv => titleIds.Contains(kv.Value.TitleId)).ToArray();
            }

            if (userId != default)
            {
                filteredApplicationPlayStatistics = filteredApplicationPlayStatistics.Where(kv => kv.Key == userId).ToArray();
            }

            for (int i = 0; i < filteredApplicationPlayStatistics.Length; i++)
            {
                entries[i] = filteredApplicationPlayStatistics[i].Value;
            }

            entryCount = filteredApplicationPlayStatistics.Length;

            return PdmResult.Success;
        }
    }
}
