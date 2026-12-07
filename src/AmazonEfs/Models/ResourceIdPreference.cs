using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;
using AmazonEfs.Models.Enums;

namespace AmazonEfs.Models;

public record ResourceIdPreference
{
    /// <summary>
    /// Identifies the EFS resource ID preference, either LONG_ID (17 characters) or SHORT_ID (8 characters).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceIdType")]
    public ResourceIdType? ResourceIdType { get; init; }

    /// <summary>
    /// Identifies the Amazon EFS resources to which the ID preference setting applies, FILE_SYSTEM and MOUNT_TARGET.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Resources")]
    public IReadOnlyList<Resource>? Resources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceIdPreference? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceIdType.ValueEquals(other.ResourceIdType)
            && Resources.ValueEquals(other.Resources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceIdType);
        hash.AddValue(Resources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
