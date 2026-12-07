using System.Text.Json.Serialization;

namespace Ryujinx.Horizon.Sdk.Account.Types
{
    [JsonConverter(typeof(JsonStringEnumConverter<AccountState>))]
    public enum AccountState
    {
        Closed,
        Open,
    }
}
