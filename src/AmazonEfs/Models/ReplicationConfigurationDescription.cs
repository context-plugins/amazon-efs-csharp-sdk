using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record ReplicationConfigurationDescription
{
    /// <summary>
    /// The ID of the source Amazon EFS file system that is being replicated.
    /// </summary>
    [JsonPropertyName("SourceFileSystemId")]
    public required string SourceFileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services Region in which the source EFS file system is located.
    /// </summary>
    [JsonPropertyName("SourceFileSystemRegion")]
    public required string SourceFileSystemRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the current source file system in the replication configuration.
    /// </summary>
    [JsonPropertyName("SourceFileSystemArn")]
    public required string SourceFileSystemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the original source EFS file system in the replication configuration.
    /// </summary>
    [JsonPropertyName("OriginalSourceFileSystemArn")]
    public required string OriginalSourceFileSystemArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Describes when the replication configuration was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// An array of destination objects. Only one destination object is supported.
    /// </summary>
    [JsonPropertyName("Destinations")]
    public required IReadOnlyList<Destination> Destinations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the Amazon Web Services account in which the source file system resides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFileSystemOwnerId")]
    public string? SourceFileSystemOwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceFileSystemId.ValueEquals(other.SourceFileSystemId)
            && SourceFileSystemRegion.ValueEquals(other.SourceFileSystemRegion)
            && SourceFileSystemArn.ValueEquals(other.SourceFileSystemArn)
            && OriginalSourceFileSystemArn.ValueEquals(other.OriginalSourceFileSystemArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && Destinations.ValueEquals(other.Destinations)
            && SourceFileSystemOwnerId.ValueEquals(other.SourceFileSystemOwnerId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceFileSystemId);
        hash.AddValue(SourceFileSystemRegion);
        hash.AddValue(SourceFileSystemArn);
        hash.AddValue(OriginalSourceFileSystemArn);
        hash.AddValue(CreationTime);
        hash.AddValue(Destinations);
        hash.AddValue(SourceFileSystemOwnerId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
