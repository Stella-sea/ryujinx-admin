using Ryujinx.Common.Logging;
using Ryujinx.Horizon.Sdk.Nsd;
using Ryujinx.Horizon.Sdk.Nsd.Detail;
using Ryujinx.Horizon.Sdk.Nsd.Types;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ryujinx.Horizon.Services.Sockets.Nsd.Ipc
{
    partial class Manager : IManager
    {
        public static readonly NsdSettings NsdSettings;
        private readonly FqdnResolver _fqdnResolver;
        private readonly bool _isInitialized = false;
        private readonly NsdServicePermissionLevel _permissionLevel;
        // TODO: use permission level for logic

        public Manager(NsdServicePermissionLevel permissionLevel)
        {
            _fqdnResolver = new FqdnResolver();
            _permissionLevel = permissionLevel;

            _isInitialized = true;
        }

        static Manager()
        {
            // TODO: Load nsd settings through the savedata 0x80000000000000B0 (nsdsave:/).

            if (!NxSettings.Settings.TryGetValue("nsd!test_mode", out object testMode))
            {
                // return NsdResult.InvalidSettingsValue;
            }

            if (!NxSettings.Settings.TryGetValue("nsd!environment_identifier", out object environmentIdentifier))
            {
                // return NsdResult.InvalidSettingsValue;
            }

            NsdSettings = new NsdSettings
            {
                Initialized = true,
                TestMode = (bool)testMode,
                Environment = (string)environmentIdentifier,
            };
        }
        
        [CmifCommand(5)] // 11.0.0+
        // GetSettingUrl() -> buffer<unknown<0x100>, 0x16>
        public NsdResult GetSettingUrl([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Url url)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(10)]
        // GetSettingName() -> buffer<unknown<0x100>, 0x16>
        public NsdResult GetSettingName([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out SettingName settingName)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(11)]
        // GetEnvironmentIdentifier() -> buffer<bytes<8> environment_identifier, 0x16>
        public NsdResult GetEnvironmentIdentifier([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x8)] out EnvironmentIdentifier environmentIdentifier)
        {
            NsdResult result = _fqdnResolver.GetEnvironmentIdentifier(out string identifier);
            
            environmentIdentifier = default;

            if (result == NsdResult.Success)
            {
                Span<EnvironmentIdentifier> identifierBuffer = new (ref environmentIdentifier);
                
                Span<byte> span = Encoding.UTF8.GetBytes(identifier).AsSpan();
                
                span.CopyTo(MemoryMarshal.AsBytes(identifierBuffer));
            }

            return result;
        }

        [CmifCommand(12)]
        // GetDeviceId() -> bytes<0x10, 1>
        public NsdResult GetDeviceId(out DeviceId deviceId)
        {
            // NOTE: Stubbed in system module.
            deviceId = default;
            
            return NsdResult.Success;
        }

        [CmifCommand(13)]
        // DeleteSettings(u32)
        public NsdResult DeleteSettings(uint deleteMode)
        {
            if (!_isInitialized)
            {
                return NsdResult.ServiceNotInitialized;
            }

            if (deleteMode > 1)
            {
                return NsdResult.InvalidArgument;
            }

            if (deleteMode == 1)
            {
                NxSettings.Settings.TryGetValue("nsd!environment_identifier", out object environmentIdentifier);

                if ((string)environmentIdentifier == NsdSettings.Environment)
                {
                    // TODO: Call nn::fs::DeleteSystemFile() to delete the savedata file and return NsdResult.
                }
                else
                {
                    // TODO: Mount the savedata file and return NsdResult.
                }
            }
            else
            {
                // TODO: Call nn::fs::DeleteSystemFile() to delete the savedata file and return NsdResult.
            }

            return NsdResult.Success;
        }
        
        [CmifCommand(14)]
        // ImportSettings(u32, buffer<unknown, 5>) -> buffer<unknown, 6>
        public NsdResult ImportSettings(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> unknownIn,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> unknownOut) 
        {
            throw new NotImplementedException();
        }

        [CmifCommand(15)] // 4.0.0+
        // SetChangeEnvironmentIdentifierDisabled(bytes<1>)
        public NsdResult SetChangeEnvironmentIdentifierDisabled(bool disabled)
        {
            // TODO: When sys:set service calls will be implemented
            /*
                if (((nn::settings::detail::GetServiceDiscoveryControlSettings() ^ disabled) & 1) != 0 )
                {
                    nn::settings::detail::SetServiceDiscoveryControlSettings(disabled & 1);
                }
            */

            Logger.Stub?.PrintStub(LogClass.ServiceNsd, new { disabled });

            return NsdResult.Success;
        }

        [CmifCommand(20)]
        // Resolve(buffer<unknown<0x100>, 0x15>) -> buffer<unknown<0x100>, 0x16>
        public NsdResult Resolve(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] in Fqdn fqdnIn,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdnOut) 
        {
            fqdnOut = default;
            
            NsdResult result = _fqdnResolver.ResolveEx(fqdnIn, out _, out string resolvedAddress);

            if ((ulong)resolvedAddress.Length > 0x100)
            {
                return NsdResult.InvalidArgument;
            }

            byte[] resolvedAddressBuffer = Encoding.UTF8.GetBytes(resolvedAddress);
            
            resolvedAddressBuffer.AsSpan().CopyTo(fqdnOut.Data);

            return result;
        }

        [CmifCommand(21)]
        // ResolveEx(buffer<unknown<0x100>, 0x15>) -> (u32, buffer<unknown<0x100>, 0x16>)
        public NsdResult ResolveEx(
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] in Fqdn fqdnIn,
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdnOut, 
            out NsdResult errorCode)
        {
            fqdnOut = default;

            NsdResult result = _fqdnResolver.ResolveEx(fqdnIn, out errorCode, out string resolvedAddress);

            if ((ulong)resolvedAddress.Length > 0x100)
            {
                return NsdResult.InvalidArgument;
            }

            byte[] resolvedAddressBuffer = Encoding.UTF8.GetBytes(resolvedAddress);

            resolvedAddressBuffer.AsSpan().CopyTo(fqdnOut.Data);

            return result;
        }
        
        [CmifCommand(30)]
        // GetNasServiceSetting(buffer<unknown<0x10>, 0x15>) -> buffer<unknown<0x108>, 0x16>
        public NsdResult GetNasServiceSetting(
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x108)] out NasServiceSetting setting, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x10)] in NasServiceName name)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(31)]
        // GetNasServiceSettingEx(buffer<unknown<0x10>, 0x15>) -> (u32, buffer<unknown<0x108>, 0x16>)
        public NsdResult GetNasServiceSettingEx(
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x108)] out NasServiceSetting setting, 
            [Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x10)] in NasServiceName name,
            out NsdResult errorCode)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(40)]
        // GetNasRequestFqdn() -> buffer<unknown<0x100>, 0x16>
        public NsdResult GetNasRequestFqdn([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdn)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(41)]
        // GetNasRequestFqdnEx() -> (u32, buffer<unknown<0x100>, 0x16>)
        public NsdResult GetNasRequestFqdnEx([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdn, out NsdResult errorCode)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(42)]
        // GetNasApiFqdn() -> buffer<unknown<0x100>, 0x16>
        public NsdResult GetNasApiFqdn([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdn)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(43)]
        // GetNasApiFqdnEx() -> (u32, buffer<unknown<0x100>, 0x16>)
        public NsdResult GetNasApiFqdnEx([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x100)] out Fqdn fqdn, out NsdResult errorCode)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(50)]
        // GetCurrentSetting() -> buffer<unknown<0x12bf0>, 0x16>
        public NsdResult GetCurrentSetting([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x12bf0)] out SaveData saveData)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(51)] // 9.0.0+
        // WriteTestParameter(buffer<?>)
        public NsdResult WriteTestParameter([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> data)
        {
            // TODO: Write test parameter through the savedata 0x80000000000000B0 (nsdsave:/test_parameter).
        
            throw new NotImplementedException();
        }

        [CmifCommand(52)] // 9.0.0+
        // ReadTestParameter() -> buffer<?>
        public NsdResult ReadTestParameter([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> data)
        {
            // TODO: Read test parameter through the savedata 0x80000000000000B0 (nsdsave:/test_parameter).
        
            throw new NotImplementedException();
        }

        [CmifCommand(60)]
        // ReadSaveDataFromFsForTest() -> buffer<unknown<0x12bf0>, 0x16>
        public NsdResult ReadSaveDataFromFsForTest([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x12bf0)] out SaveData saveData)
        {
            saveData = default;
            
            if (!_isInitialized)
            {
                return NsdResult.ServiceNotInitialized;
            }

            // TODO: Read the savedata 0x80000000000000B0 (nsdsave:/file) and write it inside the buffer.

            Logger.Stub?.PrintStub(LogClass.ServiceNsd);

            return NsdResult.Success;
        }

        [CmifCommand(61)]
        // WriteSaveDataToFsForTest(buffer<unknown<0x12bf0>, 0x15>)
        public NsdResult WriteSaveDataToFsForTest([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias | HipcBufferFlags.FixedSize, 0x12bf0)] in SaveData saveData)
        {
            if (!_isInitialized)
            {
                return NsdResult.ServiceNotInitialized;
            }

            // TODO: When sys:set service calls will be implemented
            /*
                if (nn::settings::detail::GetSettingsItemValueSize("nsd", "test_mode") != 1)
                {
                    return NsdResult.InvalidSettingsValue;
                }
            */

            if (!NsdSettings.TestMode)
            {
                return NsdResult.InvalidSettingsValue;
            }

            // TODO: Write the buffer inside the savedata 0x80000000000000B0 (nsdsave:/file).

            Logger.Stub?.PrintStub(LogClass.ServiceNsd);

            return NsdResult.Success;
        }

        [CmifCommand(62)]
        // DeleteSaveDataOfFsForTest()
        public NsdResult DeleteSaveDataOfFsForTest()
        {
            if (!_isInitialized)
            {
                return NsdResult.ServiceNotInitialized;
            }

            // TODO: When sys:set service calls will be implemented
            /*
                if (nn::settings::detail::GetSettingsItemValueSize("nsd", "test_mode") != 1)
                {
                    return NsdResult.InvalidSettingsValue;
                }
            */

            if (!NsdSettings.TestMode)
            {
                return NsdResult.InvalidSettingsValue;
            }

            // TODO: Delete the savedata 0x80000000000000B0.

            Logger.Stub?.PrintStub(LogClass.ServiceNsd);

            return NsdResult.Success;
        }

        [CmifCommand(63)] // 4.0.0+
        // IsChangeEnvironmentIdentifierDisabled() -> bytes<1>
        public NsdResult IsChangeEnvironmentIdentifierDisabled(out bool disabled)
        {
            // TODO: When sys:set service calls will be implemented use nn::settings::detail::GetServiceDiscoveryControlSettings()

            disabled = false;

            Logger.Stub?.PrintStub(LogClass.ServiceNsd, new { disabled });

            return NsdResult.Success;
        }
        
        [CmifCommand(64)] // 10.0.0+
        // SetWithoutDomainExchangeFqdns(buffer<?>)
        public NsdResult SetWithoutDomainExchangeFqdns([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<Fqdn> fqdns)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(100)] // 10.0.0+
        // GetApplicationServerEnvironmentType() -> bytes<1>
        public NsdResult GetApplicationServerEnvironmentType(out byte environmentType)
        {
            // TODO: Mount the savedata 0x80000000000000B0 (nsdsave:/test_parameter) and returns the environment type stored inside if the mount succeed.
            //       Returns NsdResult.NullOutputObject if failed.
            
            environmentType = 0;

            NsdResult result = _fqdnResolver.GetEnvironmentIdentifier(out string identifier);

            if (result != NsdResult.Success)
            {
                return result;
            }

            environmentType = identifier.AsSpan(0, 2) switch
            {
                "lp" => (byte)ApplicationServerEnvironmentType.Lp,
                "sd" => (byte)ApplicationServerEnvironmentType.Sd,
                "sp" => (byte)ApplicationServerEnvironmentType.Sp,
                "dp" => (byte)ApplicationServerEnvironmentType.Dp,
                _ => (byte)ApplicationServerEnvironmentType.None,
            };

            return NsdResult.Success;
        }
        
        [CmifCommand(101)] // 10.0.0+
        // SetApplicationServerEnvironmentType(bytes<1>)
        public NsdResult SetApplicationServerEnvironmentType(byte environmentType)
        {
            throw new NotImplementedException();
        }

        [CmifCommand(102)] // 10.0.0+
        // DeleteApplicationServerEnvironmentType()
        public NsdResult DeleteApplicationServerEnvironmentType()
        {
            throw new NotImplementedException();
        }
    }
}
