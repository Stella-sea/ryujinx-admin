namespace Ryujinx.Horizon.Sdk.Sf.Hipc
{
    public readonly struct HipcReceiveListEntry
    {
#pragma warning disable IDE0052 // Remove unread private member
        private readonly uint _addressLow;
        private readonly uint _word1;
#pragma warning restore IDE0052

        public ulong Address => ((ulong)_word1 & 0xffff) << 32 | _addressLow;
        public uint Size => _word1 >> 16;

        public HipcReceiveListEntry(ulong address, ulong size)
        {
            _addressLow = (uint)address;
            _word1 = (ushort)(address >> 32) | (uint)(size << 16);
        }
    }
}
