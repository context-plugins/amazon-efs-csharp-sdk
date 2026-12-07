using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;

namespace AmazonEfs.Models;

public record LifecycleConfigurationDescription
{
    /// <summary>
    /// An array of lifecycle management policies. EFS supports a maximum of one policy per file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LifecyclePolicies")]
    public IReadOnlyList<LifecyclePolicy>? LifecyclePolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LifecycleConfigurationDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LifecyclePolicies.ValueEquals(other.LifecyclePolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LifecyclePolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
