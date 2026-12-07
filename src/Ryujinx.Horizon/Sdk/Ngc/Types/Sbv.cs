namespace Ryujinx.Horizon.Sdk.Ngc.Types
{
    class Sbv
    {
        public SbvSelect SbvSelect { get; }

        public Set Set { get; }

        public Sbv()
        {
            SbvSelect = new SbvSelect();
            Set = new Set();
        }

        public Sbv(int length)
        {
            SbvSelect = new SbvSelect();
            Set = new Set(length);
        }

        public void Build()
        {
            Set.Build();
            SbvSelect.Build(Set.BitVector.Array, Set.BitVector.BitLength);
        }

        public bool Import(ref BinaryReader reader)
        {
            return Set.Import(ref reader) && SbvSelect.Import(ref reader);
        }
    }
}
