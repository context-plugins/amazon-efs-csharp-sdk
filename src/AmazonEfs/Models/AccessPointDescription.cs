using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;
using AmazonEfs.Models.Enums;

namespace AmazonEfs.Models;

public record AccessPointDescription
{
    /// <summary>
    /// The opaque string specified in the request to ensure idempotent creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The name of the access point. This is the value of the Name tag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The tags associated with the access point, presented as an array of Tag objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the access point, assigned by Amazon EFS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPointId")]
    public string? AccessPointId { get; init; }

    /// <summary>
    /// The unique Amazon Resource Name (ARN) associated with the access point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessPointArn")]
    public string? AccessPointArn { get; init; }

    /// <summary>
    /// The ID of the EFS file system that the access point applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemId")]
    public string? FileSystemId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PosixUser")]
    public PosixUser? PosixUser { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDirectory")]
    public RootDirectory? RootDirectory { get; init; }

    /// <summary>
    /// Identifies the Amazon Web Services account that owns the access point resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// Identifies the lifecycle phase of the access point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LifeCycleState")]
    public LifeCycleState? LifeCycleState { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessPointDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Name.ValueEquals(other.Name)
            && Tags.ValueEquals(other.Tags)
            && AccessPointId.ValueEquals(other.AccessPointId)
            && AccessPointArn.ValueEquals(other.AccessPointArn)
            && FileSystemId.ValueEquals(other.FileSystemId)
            && PosixUser.ValueEquals(other.PosixUser)
            && RootDirectory.ValueEquals(other.RootDirectory)
            && OwnerId.ValueEquals(other.OwnerId)
            && LifeCycleState.ValueEquals(other.LifeCycleState)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Name);
        hash.AddValue(Tags);
        hash.AddValue(AccessPointId);
        hash.AddValue(AccessPointArn);
        hash.AddValue(FileSystemId);
        hash.AddValue(PosixUser);
        hash.AddValue(RootDirectory);
        hash.AddValue(OwnerId);
        hash.AddValue(LifeCycleState);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
