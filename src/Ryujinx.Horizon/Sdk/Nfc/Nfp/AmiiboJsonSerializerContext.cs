using Ryujinx.Horizon.Sdk.Nfc.Nfp.Types;
using System.Text.Json.Serialization;

namespace Ryujinx.Horizon.Sdk.Nfc.Nfp
{
    [JsonSerializable(typeof(VirtualAmiiboFile))]
    internal partial class AmiiboJsonSerializerContext : JsonSerializerContext
    {
    }
}
