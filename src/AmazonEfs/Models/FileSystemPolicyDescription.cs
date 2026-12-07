using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record FileSystemPolicyDescription
{
    /// <summary>
    /// Specifies the EFS file system to which the FileSystemPolicy applies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemId")]
    public string? FileSystemId { get; init; }

    /// <summary>
    /// The JSON formatted FileSystemPolicy for the EFS file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policy")]
    public string? Policy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
