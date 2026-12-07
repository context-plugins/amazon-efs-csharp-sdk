using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Displays the file system's throughput mode. For more information, see Throughput modes in the Amazon EFS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThroughputMode>))]
public sealed class ThroughputMode : OpenStringEnum<ThroughputMode>
{
    private ThroughputMode(string value) : base(value)
    {
    }

    public static readonly ThroughputMode Bursting = new("bursting");

    public static readonly ThroughputMode Provisioned = new("provisioned");

    public static readonly ThroughputMode Elastic = new("elastic");

    public TResult Match<TResult>(Func<TResult> onBursting,
        Func<TResult> onProvisioned,
        Func<TResult> onElastic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bursting => onBursting(),
            _ when this == Provisioned => onProvisioned(),
            _ when this == Elastic => onElastic(),
            _ => otherwise(Value)
        };

    public void Match(Action onBursting, Action onProvisioned, Action onElastic, Action<string> otherwise)
    {
        if (this == Bursting) onBursting();
        else if (this == Provisioned) onProvisioned();
        else if (this == Elastic) onElastic();
        else otherwise(Value);
    }
}
