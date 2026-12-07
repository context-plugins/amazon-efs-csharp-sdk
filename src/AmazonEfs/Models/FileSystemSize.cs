using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record FileSystemSize
{
    /// <summary>
    /// The latest known metered size (in bytes) of data stored in the file system.
    /// </summary>
    [JsonPropertyName("Value")]
    public required int Value { get; init; }

    /// <summary>
    /// The time at which the size of data, returned in the Value field, was determined. The value is the integer number of seconds since 1970-01-01T00:00:00Z.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Timestamp")]
    public DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// The latest known metered size (in bytes) of data stored in the Infrequent Access storage class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueInIA")]
    public int? ValueInIa { get; init; }

    /// <summary>
    /// The latest known metered size (in bytes) of data stored in the Standard storage class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueInStandard")]
    public int? ValueInStandard { get; init; }

    /// <summary>
    /// The latest known metered size (in bytes) of data stored in the Archive storage class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueInArchive")]
    public int? ValueInArchive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
