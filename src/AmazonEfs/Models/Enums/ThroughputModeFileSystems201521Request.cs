using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Specifies the throughput mode for the file system. The mode can be bursting, provisioned, or elastic. If you set ThroughputMode to provisioned, you must also set a value for ProvisionedThroughputInMibps. After you create the file system, you can decrease your file system's Provisioned throughput or change between the throughput modes, with certain time restrictions. For more information, see Specifying throughput with provisioned mode in the Amazon EFS User Guide. Default is bursting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThroughputModeFileSystems201521Request>))]
public sealed class ThroughputModeFileSystems201521Request : OpenStringEnum<ThroughputModeFileSystems201521Request>
{
    private ThroughputModeFileSystems201521Request(string value) : base(value)
    {
    }

    public static readonly ThroughputModeFileSystems201521Request Bursting = new("bursting");

    public static readonly ThroughputModeFileSystems201521Request Provisioned = new("provisioned");

    public static readonly ThroughputModeFileSystems201521Request Elastic = new("elastic");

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
