using Ryujinx.Horizon.Sdk.Account.Types;
using System.Text.Json.Serialization;

namespace Ryujinx.Horizon.Sdk.Account.Impl
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(ProfilesJson))]
    internal partial class ProfilesJsonSerializerContext : JsonSerializerContext
    {
    }
}
