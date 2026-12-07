using Ryujinx.Horizon.Sdk.Mii;
using Ryujinx.Horizon.Sdk.Mii.Detail;
using Ryujinx.Horizon.Sdk.Mii.Types;
using Ryujinx.Horizon.Sdk.Settings;
using Ryujinx.Horizon.Sdk.Sf;
using Ryujinx.Horizon.Sdk.Sf.Hipc;
using System;

namespace Ryujinx.Horizon.Services.SharedDatabase.Mii.Ipc
{
    public partial class DatabaseService : IDatabaseService
    {
        private readonly DatabaseSessionMetadata _metadata;
        private readonly bool _isSystem;

        public DatabaseService(bool isSystem, SpecialMiiKeyCode miiKeyCode)
        {
            _metadata = SharedDatabaseService.Database.CreateSessionMetadata(miiKeyCode);
            _isSystem = isSystem;
        }

        public bool IsDatabaseTestModeEnabled()
        {
            if (NxSettings.Settings.TryGetValue("mii!is_db_test_mode_enabled", out object isDatabaseTestModeEnabled))
            {
                return (bool)isDatabaseTestModeEnabled;
            }

            return false;
        }

        [CmifCommand(0)]
        // IsUpdated(SourceFlag flag) -> bool
        public MiiResult IsUpdated(SourceFlag flag, out bool isUpdated)
        {
            isUpdated = SharedDatabaseService.Database.IsUpdated(_metadata, flag);
            
            return MiiResult.Success;
        }

        [CmifCommand(1)]
        // IsFullDatabase() -> bool
        public MiiResult IsFullDatabase(out bool isFullDatabase)
        {
            isFullDatabase = SharedDatabaseService.Database.IsFullDatabase();
            
            return MiiResult.Success;
        }
        
        [CmifCommand(2)]
        // GetCount(SourceFlag flag) -> u32
        public MiiResult GetCount(SourceFlag flag, out int count)
        {
            count = SharedDatabaseService.Database.GetCount(_metadata, flag);
            
            return MiiResult.Success;
        }
        
        [CmifCommand(3)]
        // Get(SourceFlag flag) -> (s32 count, buffer<nn::mii::CharInfoRawElement, 6>)
        public MiiResult Get
            (SourceFlag flag, 
                out int count, 
                [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<CharInfoElement> elements)
        {
            return SharedDatabaseService.Database.Get(_metadata, flag, out count, elements);
        }
        
        [CmifCommand(4)]
        // Get1(SourceFlag flag) -> (s32 count, buffer<nn::mii::CharInfo, 6>)
        public MiiResult Get1(
            SourceFlag flag, 
            out int count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<CharInfo> elements)
        {
            return SharedDatabaseService.Database.Get(_metadata, flag, out count, elements);
        }
        
        [CmifCommand(5)]
        // UpdateLatest(nn::mii::CharInfo old_char_info, SourceFlag flag) -> nn::mii::CharInfo
        public MiiResult UpdateLatest(CharInfo oldCharInfo, SourceFlag flag, out CharInfo newCharInfo)
        {
            return SharedDatabaseService.Database.UpdateLatest(_metadata, oldCharInfo, flag, out newCharInfo);
        }
        
        [CmifCommand(6)]
        // BuildRandom(Age age, Gender gender, Race race) -> nn::mii::CharInfo
        // The sdk passes gender as a uint even though it's stored as a byte
        public MiiResult BuildRandom(Age age, uint gender, Race race, out CharInfo charInfo)
        {
            if (age > Age.All || (Gender)gender > Gender.All || race > Race.All)
            {
                charInfo = default;

                return MiiResult.InvalidArgument;
            }

            SharedDatabaseService.Database.BuildRandom(age, (Gender)gender, race, out charInfo);

            return MiiResult.Success;
        }
        
        [CmifCommand(7)]
        // BuildDefault(u32 index) -> nn::mii::CharInfoRaw
        public MiiResult BuildDefault(uint index, out CharInfo charInfo)
        {
            if (index >= DefaultMii.TableLength)
            {
                charInfo = default;

                return MiiResult.InvalidArgument;
            }

            SharedDatabaseService.Database.BuildDefault(index, out charInfo);

            return MiiResult.Success;
        }
        
        [CmifCommand(8)]
        // Get2(SourceFlag flag) -> (u32 count, buffer<nn::mii::StoreDataElement, 6>)
        public MiiResult Get2(
            SourceFlag flag, 
            out int count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<StoreDataElement> elements)
        {
            if (!_isSystem)
            {
                count = -1;

                return MiiResult.PermissionDenied;
            }

            return SharedDatabaseService.Database.Get(_metadata, flag, out count, elements);
        }
        
        [CmifCommand(9)]
        // Get3(SourceFlag flag) -> (u32 count, buffer<nn::mii::StoreData, 6>)
        public MiiResult Get3(
            SourceFlag flag, 
            out int count, 
            [Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<StoreData> elements)
        {
            if (!_isSystem)
            {
                count = -1;

                return MiiResult.PermissionDenied;
            }

            return SharedDatabaseService.Database.Get(_metadata, flag, out count, elements);
        }
        
        [CmifCommand(10)]
        // UpdateLatest1(nn::mii::StoreData old_store_data, SourceFlag flag) -> nn::mii::StoreData
        public MiiResult UpdateLatest1(StoreData oldStoreData, SourceFlag flag, out StoreData newStoreData)
        {
            if (!_isSystem)
            {
                newStoreData = default;

                return MiiResult.PermissionDenied;
            }

            return SharedDatabaseService.Database.UpdateLatest(_metadata, oldStoreData, flag, out newStoreData);
        }
        
        [CmifCommand(11)]
        // FindIndex(nn::mii::CreateId create_id, bool is_special) -> s32
        public MiiResult FindIndex(CreateId createId, bool isSpecial, out int index)
        {
            if (!_isSystem)
            {
                index = -1;

                return MiiResult.PermissionDenied;
            }

            index = SharedDatabaseService.Database.FindIndex(createId, isSpecial);

            return MiiResult.Success;
        }
        
        [CmifCommand(12)]
        // Move(nn::mii::CreateId create_id, s32 new_index)
        public MiiResult Move(CreateId createId, int newIndex)
        {
            if (!_isSystem)
            {
                return MiiResult.PermissionDenied;
            }

            if (newIndex > 0 && SharedDatabaseService.Database.GetCount(_metadata, SourceFlag.Database) > newIndex)
            {
                return SharedDatabaseService.Database.Move(_metadata, newIndex, createId);
            }

            return MiiResult.InvalidArgument;
        }
        
        [CmifCommand(13)]
        // AddOrReplace(nn::mii::StoreData store_data)
        public MiiResult AddOrReplace(StoreData storeData)
        {
            if (!_isSystem)
            {
                return MiiResult.PermissionDenied;
            }

            return SharedDatabaseService.Database.AddOrReplace(_metadata, storeData);
        }
        
        [CmifCommand(14)]
        // Delete(nn::mii::CreateId create_id)
        public MiiResult Delete(CreateId createId)
        {
            if (!_isSystem)
            {
                return MiiResult.PermissionDenied;
            }

            return SharedDatabaseService.Database.Delete(_metadata, createId);
        }
        
        [CmifCommand(15)]
        // DestroyFile()
        public MiiResult DestroyFile()
        {
            if (!IsDatabaseTestModeEnabled())
            {
                return MiiResult.TestModeNotEnabled;
            }

            return SharedDatabaseService.Database.DestroyFile(_metadata);
        }
        
        [CmifCommand(16)]
        // DeleteFile()
        public MiiResult DeleteFile()
        {
            if (!IsDatabaseTestModeEnabled())
            {
                return MiiResult.TestModeNotEnabled;
            }

            return SharedDatabaseService.Database.DeleteFile();
        }
        
        [CmifCommand(17)]
        // Format()
        public MiiResult Format()
        {
            if (!IsDatabaseTestModeEnabled())
            {
                return MiiResult.TestModeNotEnabled;
            }

            SharedDatabaseService.Database.Format(_metadata);

            return MiiResult.Success;
        }
        
        [CmifCommand(18)]
        // Import(buffer<bytes, 5>)
        public MiiResult Import([Buffer(HipcBufferFlags.In | HipcBufferFlags.MapAlias)] Span<byte> data)
        {
            if (!IsDatabaseTestModeEnabled())
            {
                return MiiResult.TestModeNotEnabled;
            }

            throw new NotImplementedException();
        }
        
        [CmifCommand(19)]
        // Export() -> buffer<bytes, 6>
        public MiiResult Export([Buffer(HipcBufferFlags.Out | HipcBufferFlags.MapAlias)] Span<byte> data)
        {
            if (!IsDatabaseTestModeEnabled())
            {
                return MiiResult.TestModeNotEnabled;
            }

            throw new NotImplementedException();
        }
        
        [CmifCommand(20)]
        // IsBrokenDatabaseWithClearFlag() -> bool
        public MiiResult IsBrokenDatabaseWithClearFlag(out bool isBrokenDatabase)
        {
            if (!_isSystem)
            {
                isBrokenDatabase = false;

                return MiiResult.PermissionDenied;
            }

            isBrokenDatabase = SharedDatabaseService.Database.IsBrokenDatabaseWithClearFlag();

            return MiiResult.Success;
        }
        
        [CmifCommand(21)]
        // GetIndex(nn::mii::CharInfo char_info) -> s32
        public MiiResult GetIndex(CharInfo charInfo, out int index)
        {
            return SharedDatabaseService.Database.GetIndex(_metadata, charInfo, out index);
        }
        
        [CmifCommand(22)] // 5.0.0+
        // SetInterfaceVersion(u32 version)
        public MiiResult SetInterfaceVersion(uint interfaceVersion)
        {
            SharedDatabaseService.Database.SetInterfaceVersion(_metadata, interfaceVersion);

            return MiiResult.Success;
        }
        
        [CmifCommand(23)] // 5.0.0+
        // Convert(nn::mii::Ver3StoreData ver3_store_data) -> nn::mii::CharInfo
        public MiiResult Convert(Ver3StoreData ver3StoreData, out CharInfo charInfo)
        {
            throw new NotImplementedException();
        }
        
        [CmifCommand(24)] // 7.0.0+
        // ConvertCoreDataToCharInfo(nn::mii::CoreData core_data) -> nn::mii::CharInfo
        public MiiResult ConvertCoreDataToCharInfo(CoreData coreData, out CharInfo charInfo)
        {
            return SharedDatabaseService.Database.ConvertCoreDataToCharInfo(coreData, out charInfo);
        }
        
        [CmifCommand(25)] // 7.0.0+
        // ConvertCharInfoToCoreData(nn::mii::CharInfo char_info) -> nn::mii::CoreData
        public MiiResult ConvertCharInfoToCoreData(CharInfo charInfo, out CoreData coreData)
        {
            return SharedDatabaseService.Database.ConvertCharInfoToCoreData(charInfo, out coreData);
        }
        
        [CmifCommand(26)] // 10.2.0+
        // Append(nn::mii::CharInfo char_info)
        public MiiResult Append(CharInfo charInfo)
        {
            return SharedDatabaseService.Database.Append(_metadata, charInfo);
        }
    }
}
