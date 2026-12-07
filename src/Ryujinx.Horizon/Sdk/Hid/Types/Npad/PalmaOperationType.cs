namespace Ryujinx.Horizon.Sdk.Hid.Types.Npad
{
    enum PalmaOperationType : ulong
    {
    PlayActivity,
    SetFrModeType,
    ReadStep,
    EnableStep,
    ResetStep,
    ReadApplicationSection,
    WriteApplicationSection,
    ReadUniqueCode,
    SetUniqueCodeInvalid,
    WriteActivityEntry,
    WriteRgbLedPatternEntry,
    WriteWaveEntry,
    ReadDataBaseIdentificationVersion,
    WriteDataBaseIdentificationVersion,
    SuspendFeature,
    ReadPlayLog,
    ResetPlayLog
    }
}
