namespace Ryujinx.Horizon.Sdk.Ncm.Types
{
    public readonly record struct ApplicationId
    {
        public readonly ulong Id;

        public static int Length => sizeof(ulong);

        public static ApplicationId First => new(0x0100000000010000);

        public static ApplicationId Last => new(0x01FFFFFFFFFFFFFF);

        public static ApplicationId Invalid => new(0);

        public bool IsValid => Id >= First.Id && Id <= Last.Id;

        public ApplicationId(ulong id)
        {
            Id = id;
        }

        public override string ToString()
        {
            return $"0x{Id:x}";
        }
    }
}
