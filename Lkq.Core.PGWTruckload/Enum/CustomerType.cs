using System.Text.Json.Serialization;

namespace Lkq.Core.PGWTruckload.Enum
{
    public enum CustomerType
    {
        [JsonPropertyName("Master")]
        Master,
        [JsonPropertyName("ShipTo")]
        Shipto,
        [JsonPropertyName("General")]
        General
    }
}
