namespace Ryujinx.Horizon.Sdk.Ngc.Types
{
    class Set
    {
        public const int BitsPerWord = 32;

        public BitVector32 BitVector { get; }

        public SbvRank SbvRank { get; }

        public Set()
        {
            BitVector = new BitVector32();
            SbvRank = new SbvRank();
        }

        public Set(int length)
        {
            BitVector = new BitVector32(length);
            SbvRank = new SbvRank();
        }

        public void Build()
        {
            SbvRank.Build(BitVector.Array, BitVector.BitLength);
        }

        public bool Import(ref BinaryReader reader)
        {
            return BitVector.Import(ref reader) && SbvRank.Import(ref reader, BitVector.BitLength);
        }

        public bool Has(int index)
        {
            return BitVector.Has(index);
        }

        public bool TurnOn(int index, int count)
        {
            return BitVector.TurnOn(index, count);
        }

        public bool TurnOn(int index)
        {
            return BitVector.TurnOn(index);
        }

        public int Rank1(int index)
        {
            if ((uint)index >= (uint)BitVector.BitLength)
            {
                index = BitVector.BitLength - 1;
            }

            return SbvRank.CalcRank1(index, BitVector.Array);
        }

        public int Select0(int index)
        {
            int length = BitVector.BitLength;
            int rankIndex = SbvRank.CalcRank1(length - 1, BitVector.Array);

            if ((uint)index < (uint)(length - rankIndex))
            {
                return SbvRank.CalcSelect0(index, length, BitVector.Array);
            }

            return -1;
        }
    }
}
