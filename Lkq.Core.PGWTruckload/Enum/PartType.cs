using System.Text.Json.Serialization;

namespace Lkq.Core.PGWTruckload.Enum
{

    public enum PartType
    {
        [JsonPropertyName("GlassPart")]
        GlassPart,
        [JsonPropertyName("SundryPart")]
        SundryPart,
    }
}
