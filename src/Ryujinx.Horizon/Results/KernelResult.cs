namespace Ryujinx.Horizon.Results
{
    public static class KernelResult
    {
        private const int ModuleId = 1;

        public static Result SessionCountExceeded => ResultExtensions.New(ModuleId, 7);
        public static Result InvalidCapability => ResultExtensions.New(ModuleId, 14);
        public static Result ThreadNotStarted => ResultExtensions.New(ModuleId, 57);
        public static Result ThreadTerminating => ResultExtensions.New(ModuleId, 59);
        public static Result InvalidSize => ResultExtensions.New(ModuleId, 101);
        public static Result InvalidAddress => ResultExtensions.New(ModuleId, 102);
        public static Result OutOfResource => ResultExtensions.New(ModuleId, 103);
        public static Result OutOfMemory => ResultExtensions.New(ModuleId, 104);
        public static Result HandleTableFull => ResultExtensions.New(ModuleId, 105);
        public static Result InvalidMemState => ResultExtensions.New(ModuleId, 106);
        public static Result InvalidPermission => ResultExtensions.New(ModuleId, 108);
        public static Result InvalidMemRange => ResultExtensions.New(ModuleId, 110);
        public static Result InvalidPriority => ResultExtensions.New(ModuleId, 112);
        public static Result InvalidCpuCore => ResultExtensions.New(ModuleId, 113);
        public static Result InvalidHandle => ResultExtensions.New(ModuleId, 114);
        public static Result UserCopyFailed => ResultExtensions.New(ModuleId, 115);
        public static Result InvalidCombination => ResultExtensions.New(ModuleId, 116);
        public static Result TimedOut => ResultExtensions.New(ModuleId, 117);
        public static Result Cancelled => ResultExtensions.New(ModuleId, 118);
        public static Result MaximumExceeded => ResultExtensions.New(ModuleId, 119);
        public static Result InvalidEnumValue => ResultExtensions.New(ModuleId, 120);
        public static Result NotFound => ResultExtensions.New(ModuleId, 121);
        public static Result InvalidThread => ResultExtensions.New(ModuleId, 122);
        public static Result PortRemoteClosed => ResultExtensions.New(ModuleId, 123);
        public static Result InvalidState => ResultExtensions.New(ModuleId, 125);
        public static Result ReservedValue => ResultExtensions.New(ModuleId, 126);
        public static Result PortClosed => ResultExtensions.New(ModuleId, 131);
        public static Result ResLimitExceeded => ResultExtensions.New(ModuleId, 132);
        public static Result ReceiveListBroken => ResultExtensions.New(ModuleId, 258);
        public static Result OutOfVaSpace => ResultExtensions.New(ModuleId, 259);
        public static Result CmdBufferTooSmall => ResultExtensions.New(ModuleId, 260);
    }
}
