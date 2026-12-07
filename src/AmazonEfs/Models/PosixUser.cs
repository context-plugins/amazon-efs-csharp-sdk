using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record PosixUser
{
    /// <summary>
    /// The POSIX user ID used for all file system operations using this access point.
    /// </summary>
    [JsonPropertyName("Uid")]
    public required int Uid { get; init; }

    /// <summary>
    /// The POSIX group ID used for all file system operations using this access point.
    /// </summary>
    [JsonPropertyName("Gid")]
    public required int Gid { get; init; }

    /// <summary>
    /// Secondary POSIX group IDs used for all file system operations using this access point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryGids")]
    public IReadOnlyList<int>? SecondaryGids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PosixUser? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uid.ValueEquals(other.Uid)
            && Gid.ValueEquals(other.Gid)
            && SecondaryGids.ValueEquals(other.SecondaryGids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uid);
        hash.AddValue(Gid);
        hash.AddValue(SecondaryGids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
