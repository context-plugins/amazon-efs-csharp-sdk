using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record PutAccountPreferencesResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdPreference")]
    public ResourceIdPreference? ResourceIdPreference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
