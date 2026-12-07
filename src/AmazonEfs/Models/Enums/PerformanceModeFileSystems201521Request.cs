using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// The performance mode of the file system. We recommend generalPurpose performance mode for all file systems. File systems using the maxIO performance mode can scale to higher levels of aggregate throughput and operations per second with a tradeoff of slightly higher latencies for most file operations. The performance mode can't be changed after the file system has been created. The maxIO mode is not supported on One Zone file systems. Due to the higher per-operation latencies with Max I/O, we recommend using General Purpose performance mode for all file systems. Default is generalPurpose.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PerformanceModeFileSystems201521Request>))]
public sealed class PerformanceModeFileSystems201521Request : OpenStringEnum<PerformanceModeFileSystems201521Request>
{
    private PerformanceModeFileSystems201521Request(string value) : base(value)
    {
    }

    public static readonly PerformanceModeFileSystems201521Request GeneralPurpose = new("generalPurpose");

    public static readonly PerformanceModeFileSystems201521Request MaxIo = new("maxIO");

    public TResult Match<TResult>(Func<TResult> onGeneralPurpose,
        Func<TResult> onMaxIo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GeneralPurpose => onGeneralPurpose(),
            _ when this == MaxIo => onMaxIo(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneralPurpose, Action onMaxIo, Action<string> otherwise)
    {
        if (this == GeneralPurpose) onGeneralPurpose();
        else if (this == MaxIo) onMaxIo();
        else otherwise(Value);
    }
}
