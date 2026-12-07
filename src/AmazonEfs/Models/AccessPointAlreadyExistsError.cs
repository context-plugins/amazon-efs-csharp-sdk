using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record AccessPointAlreadyExistsError
{
    [JsonPropertyName("ErrorCode")]
    public required string ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonPropertyName("AccessPointId")]
    public required string AccessPointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
