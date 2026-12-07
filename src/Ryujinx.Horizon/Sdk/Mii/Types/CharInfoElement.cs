using System.Runtime.InteropServices;

namespace Ryujinx.Horizon.Sdk.Mii.Types
{
    [StructLayout(LayoutKind.Sequential, Size = 0x5C)]
    public struct CharInfoElement : IElement
    {
        public CharInfo CharInfo;
        public Source Source;

        public void SetFromStoreData(StoreData storeData)
        {
            CharInfo.SetFromStoreData(storeData);
        }

        public void SetSource(Source source)
        {
            Source = source;
        }
    }
}
