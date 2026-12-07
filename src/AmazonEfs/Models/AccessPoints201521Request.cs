using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record AccessPoints201521Request
{
    /// <summary>
    /// A string of up to 64 ASCII characters that Amazon EFS uses to ensure idempotent creation.
    /// </summary>
    [JsonPropertyName("ClientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creates tags associated with the access point. Each tag is a key-value pair, each key must be unique. For more information, see Tagging Amazon Web Services resources in the Amazon Web Services General Reference Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the EFS file system that the access point provides access to.
    /// </summary>
    [JsonPropertyName("FileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PosixUser")]
    public PosixUser? PosixUser { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDirectory")]
    public RootDirectory? RootDirectory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AccessPoints201521Request? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && FileSystemId.ValueEquals(other.FileSystemId)
            && PosixUser.ValueEquals(other.PosixUser)
            && RootDirectory.ValueEquals(other.RootDirectory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(FileSystemId);
        hash.AddValue(PosixUser);
        hash.AddValue(RootDirectory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
