using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// (Optional) Updates the file system's throughput mode. If you're not updating your throughput mode, you don't need to provide this value in your request. If you are changing the ThroughputMode to provisioned, you must also set a value for ProvisionedThroughputInMibps.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ThroughputModeFileSystems201521RequestUpdateFileSystem>))]
public sealed class ThroughputModeFileSystems201521RequestUpdateFileSystem : OpenStringEnum<ThroughputModeFileSystems201521RequestUpdateFileSystem>
{
    private ThroughputModeFileSystems201521RequestUpdateFileSystem(string value) : base(value)
    {
    }

    public static readonly ThroughputModeFileSystems201521RequestUpdateFileSystem Bursting = new("bursting");

    public static readonly ThroughputModeFileSystems201521RequestUpdateFileSystem Provisioned = new("provisioned");

    public static readonly ThroughputModeFileSystems201521RequestUpdateFileSystem Elastic = new("elastic");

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
