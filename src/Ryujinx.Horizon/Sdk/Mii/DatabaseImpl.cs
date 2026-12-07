using Ryujinx.Horizon.Sdk.Mii.Types;
using Ryujinx.Horizon.Services.SharedDatabase;
using System;

namespace Ryujinx.Horizon.Sdk.Mii
{
    public class DatabaseImpl
    {
        private UtilityImpl _utilityImpl;
        private readonly MiiDatabaseManager _miiDatabase;
        private bool _isBroken;

        public DatabaseImpl(bool skipInitialization = false)
        {
            _miiDatabase = new MiiDatabaseManager();

            if (!skipInitialization)
            {
                _utilityImpl = new UtilityImpl();
                _miiDatabase.InitializeDatabase(SharedDatabaseService.SdbClient);
                _miiDatabase.LoadFromFile(out _isBroken);
            }
        }

        public bool IsUpdated(DatabaseSessionMetadata metadata, SourceFlag flag)
        {
            if (flag.HasFlag(SourceFlag.Database))
            {
                return _miiDatabase.IsUpdated(metadata);
            }

            return false;
        }

        public bool IsBrokenDatabaseWithClearFlag()
        {
            bool result = _isBroken;

            if (_isBroken)
            {
                _isBroken = false;

                Format(new DatabaseSessionMetadata(0, new SpecialMiiKeyCode()));
            }

            return result;
        }

        public bool IsFullDatabase()
        {
            return _miiDatabase.IsFullDatabase();
        }

        private MiiResult GetDefault<T>(SourceFlag flag, ref int count, Span<T> elements) where T : struct, IElement
        {
            if (!flag.HasFlag(SourceFlag.Default))
            {
                return MiiResult.Success;
            }

            for (uint i = 0; i < DefaultMii.TableLength; i++)
            {
                if (count >= elements.Length)
                {
                    return MiiResult.BufferTooSmall;
                }

                elements[count] = default;
                elements[count].SetFromStoreData(StoreData.BuildDefault(_utilityImpl, i));
                elements[count].SetSource(Source.Default);

                count++;
            }

            return MiiResult.Success;
        }

        public MiiResult UpdateLatest<T>(DatabaseSessionMetadata metadata, T oldMiiData, SourceFlag flag, out T newMiiData) where T : unmanaged, IStoredData<T>
        {
            newMiiData = default;

            if (!flag.HasFlag(SourceFlag.Database))
            {
                return MiiResult.NotFound;
            }

            if (metadata.IsInterfaceVersionSupported(1) && !oldMiiData.IsValid())
            {
                return oldMiiData.InvalidData;
            }

            MiiResult result = _miiDatabase.FindIndex(metadata, out int index, oldMiiData.CreateId);

            if (result == MiiResult.Success)
            {
                _miiDatabase.Get(metadata, index, out StoreData storeData);

                if (storeData.Type != oldMiiData.Type)
                {
                    return MiiResult.NotFound;
                }

                newMiiData.SetFromStoreData(storeData);

                if (oldMiiData.Equals(newMiiData))
                {
                    return MiiResult.NotUpdated;
                }
            }

            return result;
        }

        public MiiResult Get<T>(DatabaseSessionMetadata metadata, SourceFlag flag, out int count, Span<T> elements) where T : struct, IElement
        {
            count = 0;

            if (!flag.HasFlag(SourceFlag.Database))
            {
                return GetDefault(flag, ref count, elements);
            }

            int databaseCount = _miiDatabase.GetCount(metadata);

            for (int i = 0; i < databaseCount; i++)
            {
                if (count >= elements.Length)
                {
                    return MiiResult.BufferTooSmall;
                }

                _miiDatabase.Get(metadata, i, out StoreData storeData);

                elements[count] = default;
                elements[count].SetFromStoreData(storeData);
                elements[count].SetSource(Source.Database);

                count++;
            }

            return GetDefault(flag, ref count, elements);
        }

        public DatabaseSessionMetadata CreateSessionMetadata(SpecialMiiKeyCode miiKeyCode)
        {
            return _miiDatabase.CreateSessionMetadata(miiKeyCode);
        }

        public void SetInterfaceVersion(DatabaseSessionMetadata metadata, uint interfaceVersion)
        {
            _miiDatabase.SetInterfaceVersion(metadata, interfaceVersion);
        }

        public void Format(DatabaseSessionMetadata metadata)
        {
            _miiDatabase.FormatDatabase(metadata);
            _miiDatabase.SaveDatabase();
        }

        public MiiResult DestroyFile(DatabaseSessionMetadata metadata)
        {
            _isBroken = true;

            return _miiDatabase.DestroyFile(metadata);
        }

        public void BuildDefault(uint index, out CharInfo charInfo)
        {
            StoreData storeData = StoreData.BuildDefault(_utilityImpl, index);

            charInfo = default;

            charInfo.SetFromStoreData(storeData);
        }

        public void BuildRandom(Age age, Gender gender, Race race, out CharInfo charInfo)
        {
            StoreData storeData = StoreData.BuildRandom(_utilityImpl, age, gender, race);

            charInfo = default;

            charInfo.SetFromStoreData(storeData);
        }

        public MiiResult DeleteFile()
        {
            return _miiDatabase.DeleteFile();
        }

        public MiiResult ConvertCoreDataToCharInfo(CoreData coreData, out CharInfo charInfo)
        {
            charInfo = new CharInfo();

            if (!coreData.IsValid())
            {
                return MiiResult.InvalidCoreData;
            }

            StoreData storeData = StoreData.BuildFromCoreData(_utilityImpl, coreData);

            if (!storeData.CoreData.Nickname.IsValidForFontRegion(storeData.CoreData.FontRegion))
            {
                storeData.CoreData.Nickname = Nickname.Question;
                storeData.UpdateCrc();
            }

            charInfo.SetFromStoreData(storeData);

            return MiiResult.Success;
        }

        public int FindIndex(CreateId createId, bool isSpecial)
        {
            if (_miiDatabase.FindIndex(out int index, createId, isSpecial) == MiiResult.Success)
            {
                return index;
            }

            return -1;
        }

        public int GetCount(DatabaseSessionMetadata metadata, SourceFlag flag)
        {
            int count = 0;

            if (flag.HasFlag(SourceFlag.Default))
            {
                count += DefaultMii.TableLength;
            }

            if (flag.HasFlag(SourceFlag.Database))
            {
                count += _miiDatabase.GetCount(metadata);
            }

            return count;
        }

        public MiiResult Move(DatabaseSessionMetadata metadata, int index, CreateId createId)
        {
            MiiResult result = _miiDatabase.Move(metadata, index, createId);

            if (result == MiiResult.Success)
            {
                result = _miiDatabase.SaveDatabase();
            }

            return result;
        }

        public MiiResult Delete(DatabaseSessionMetadata metadata, CreateId createId)
        {
            MiiResult result = _miiDatabase.Delete(metadata, createId);

            if (result == MiiResult.Success)
            {
                result = _miiDatabase.SaveDatabase();
            }

            return result;
        }

        public MiiResult AddOrReplace(DatabaseSessionMetadata metadata, StoreData storeData)
        {
            MiiResult result = _miiDatabase.AddOrReplace(metadata, storeData);

            if (result == MiiResult.Success)
            {
                result = _miiDatabase.SaveDatabase();
            }

            return result;
        }

        public MiiResult Append(DatabaseSessionMetadata metadata, CharInfo charInfo)
        {
            MiiResult result = _miiDatabase.Append(metadata, _utilityImpl, charInfo);

            if (result == MiiResult.Success)
            {
                result = _miiDatabase.SaveDatabase();
            }

            return result;
        }

        public MiiResult ConvertCharInfoToCoreData(CharInfo charInfo, out CoreData coreData)
        {
            coreData = new CoreData();

            if (!charInfo.IsValid())
            {
                return MiiResult.InvalidCharInfo;
            }

            coreData.SetFromCharInfo(charInfo);

            if (!coreData.Nickname.IsValidForFontRegion(coreData.FontRegion))
            {
                coreData.Nickname = Nickname.Question;
            }

            return MiiResult.Success;
        }

        public MiiResult GetIndex(DatabaseSessionMetadata metadata, CharInfo charInfo, out int index)
        {
            if (!charInfo.IsValid())
            {
                index = -1;

                return MiiResult.InvalidCharInfo;
            }

            if (_miiDatabase.FindIndex(out index, charInfo.CreateId, metadata.MiiKeyCode.IsEnabledSpecialMii()) != MiiResult.Success)
            {
                return MiiResult.NotFound;
            }

            return MiiResult.Success;
        }
    }
}
