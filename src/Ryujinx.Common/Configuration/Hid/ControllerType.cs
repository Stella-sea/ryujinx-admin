using System;
using System.Text.Json.Serialization;

namespace Ryujinx.Common.Configuration.Hid
{
    // This enum is based on Ryujinx.Horizon.Sdk.Hid.Hid.Types.Npad.NpadStyleTag and should be kept up to date,
    // but with the controller names instead of code names
    [Flags]
    [JsonConverter(typeof(JsonStringEnumConverter<ControllerType>))]
    public enum ControllerType
    {
        None,
        ProController = 1 << 0,
        Handheld = 1 << 1,
        JoyconPair = 1 << 2,
        JoyconLeft = 1 << 3,
        JoyconRight = 1 << 4,
        Gamecube = 1 << 5,
        Pokeball = 1 << 6,
        NES = 1 << 7,
        NESHandheld = 1 << 8,
        SNES = 1 << 9,
        N64 = 1 << 10,
        Genesis = 1 << 11,
        SystemExternal = 1 << 29,
        System = 1 << 30,
    }
}
