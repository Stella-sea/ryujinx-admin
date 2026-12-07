using Ryujinx.Horizon.Common;
using Ryujinx.Horizon.Kernel.Memory;
using Ryujinx.Horizon.Sdk.Ncm.Types;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Spl;
using Ryujinx.Horizon.Sdk.Spl.Detail;
using Ryujinx.Horizon.Sdk.Spl.Types;
using Ryujinx.Horizon.Services.Ncm;

namespace Ryujinx.Horizon.Services.Spl.Ipc
{
    partial class GeneralInterface : IGeneralInterface
    {
        [CmifCommand(0)]
        // GetConfig(u32 config_item) -> u64 config_value
        public SplResult GetConfig(ConfigItem configItem, out ulong configValue)
        {
            configValue = 0;
            
            // NOTE: Nintendo explicitly blacklists package2 hash here, amusingly.
            //       This is not blacklisted in safemode, but we're never in safe mode...
            if (configItem == ConfigItem.Package2Hash)
            {
                return SplResult.InvalidArguments;
            }

            // TODO: This should call svcCallSecureMonitor using arg 0xC3000002.
            //       Since it's currently not implemented we can use a private method for now.
            SplResult result = SmcGetConfig(out configValue, configItem);

            // Nintendo has some special handling here for hardware type/is_retail.
            if (result == SplResult.InvalidArgument)
            {
                switch (configItem)
                {
                    case ConfigItem.HardwareType:
                        configValue = (ulong)HardwareType.Icosa;
                        result = SplResult.Success;
                        break;
                    case ConfigItem.HardwareState:
                        configValue = (ulong)HardwareState.Development;
                        result = SplResult.Success;
                        break;
                }
            }

            return result;
        }

        private SplResult SmcGetConfig(out ulong configValue, ConfigItem configItem)
        {
            configValue = 0;

#pragma warning disable IDE0059 // Remove unnecessary value assignment
            SystemVersion version = NcmService.ContentManager.GetCurrentFirmwareVersion();
#pragma warning restore IDE0059
            MemorySize memorySize = Device.Current.Config.MemoryConfiguration.KernelMemorySize;

            switch (configItem)
            {
                case ConfigItem.DisableProgramVerification:
                    configValue = 0;
                    break;
                case ConfigItem.DramId:
                    if (memorySize == MemorySize.MemorySize8GiB)
                    {
                        configValue = (ulong)DramId.IowaSamsung8GiB;
                    }
                    else if (memorySize == MemorySize.MemorySize6GiB)
                    {
                        configValue = (ulong)DramId.IcosaSamsung6GiB;
                    }
                    else
                    {
                        configValue = (ulong)DramId.IcosaSamsung4GiB;
                    }

                    break;
                case ConfigItem.SecurityEngineInterruptNumber:
                    return SplResult.NotImplemented;
                case ConfigItem.FuseVersion:
                    return SplResult.NotImplemented;
                case ConfigItem.HardwareType:
                    configValue = (ulong)HardwareType.Icosa;
                    break;
                case ConfigItem.HardwareState:
                    configValue = (ulong)HardwareState.Production;
                    break;
                case ConfigItem.IsRecoveryBoot:
                    configValue = 0;
                    break;
                case ConfigItem.DeviceId:
                    return SplResult.NotImplemented;
                case ConfigItem.BootReason:
                    // This was removed in firmware 4.0.0.
                    return SplResult.InvalidArgument;
                case ConfigItem.MemoryMode:
                    configValue = (ulong)Device.Current.Config.MemoryConfiguration;
                    break;
                case ConfigItem.IsDevelopmentFunctionEnabled:
                    configValue = 0;
                    break;
                case ConfigItem.KernelConfiguration:
                    return SplResult.NotImplemented;
                case ConfigItem.IsChargerHiZModeEnabled:
                    return SplResult.NotImplemented;
                case ConfigItem.QuestState:
                    return SplResult.NotImplemented;
                case ConfigItem.RegulatorType:
                    return SplResult.NotImplemented;
                case ConfigItem.DeviceUniqueKeyGeneration:
                    return SplResult.NotImplemented;
                case ConfigItem.Package2Hash:
                    return SplResult.NotImplemented;
                default:
                    return SplResult.InvalidArgument;
            }

            return SplResult.Success;
        }
    }
}
