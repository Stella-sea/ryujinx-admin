using Ryujinx.Horizon.Sdk.Mii.Types;
using Ryujinx.Horizon.Sdk.Sf;
using System;

namespace Ryujinx.Horizon.Sdk.Mii.Detail
{
    interface IDatabaseService : IServiceObject
    {
        public MiiResult IsUpdated(SourceFlag flag, out bool isUpdated);
        public MiiResult IsFullDatabase(out bool usFullDatabase);
        public MiiResult GetCount(SourceFlag flag, out int count);
        public MiiResult Get(SourceFlag flag, out int count, Span<CharInfoElement> elements);
        public MiiResult Get1(SourceFlag flag, out int count, Span<CharInfo> infos);
        public MiiResult UpdateLatest(CharInfo oldCharInfo, SourceFlag flag, out CharInfo newCharInfo);
        public MiiResult BuildRandom(Age age, uint gender, Race race, out CharInfo charInfo);
        public MiiResult BuildDefault(uint index, out CharInfo charInfo);
        public MiiResult Get2(SourceFlag flag, out int count, Span<StoreDataElement> elements);
        public MiiResult Get3(SourceFlag flag, out int count, Span<StoreData> elements);
        public MiiResult UpdateLatest1(StoreData oldStoreData, SourceFlag flag, out StoreData newStoreData);
        public MiiResult FindIndex(CreateId createId, bool isSpecial, out int index);
        public MiiResult Move(CreateId createId, int newIndex);
        public MiiResult AddOrReplace(StoreData storeData);
        public MiiResult Delete(CreateId createId);
        public MiiResult DestroyFile();
        public MiiResult DeleteFile();
        public MiiResult Format();
        public MiiResult Import(Span<byte> data);
        public MiiResult Export(Span<byte> data);
        public MiiResult IsBrokenDatabaseWithClearFlag(out bool isBrokenDatabase);
        public MiiResult GetIndex(CharInfo charInfo, out int index);
        public MiiResult SetInterfaceVersion(uint interfaceVersion);
        public MiiResult Convert(Ver3StoreData ver3StoreData, out CharInfo charInfo);
        public MiiResult ConvertCoreDataToCharInfo(CoreData coreData, out CharInfo charInfo);
        public MiiResult ConvertCharInfoToCoreData(CharInfo charInfo, out CoreData coreData);
        public MiiResult Append(CharInfo charInfo);
    }
}
