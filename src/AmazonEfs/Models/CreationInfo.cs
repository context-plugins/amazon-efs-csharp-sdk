using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record CreationInfo
{
    /// <summary>
    /// Specifies the POSIX user ID to apply to the RootDirectory. Accepts values from 0 to 2^32 (4294967295).
    /// </summary>
    [JsonPropertyName("OwnerUid")]
    public required int OwnerUid { get; init; }

    /// <summary>
    /// Specifies the POSIX group ID to apply to the RootDirectory. Accepts values from 0 to 2^32 (4294967295).
    /// </summary>
    [JsonPropertyName("OwnerGid")]
    public required int OwnerGid { get; init; }

    /// <summary>
    /// Specifies the POSIX permissions to apply to the RootDirectory, in the format of an octal number representing the file's mode bits.
    /// </summary>
    [JsonPropertyName("Permissions")]
    public required string Permissions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
