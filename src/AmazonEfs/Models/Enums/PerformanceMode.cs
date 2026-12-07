using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// The performance mode of the file system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PerformanceMode>))]
public sealed class PerformanceMode : OpenStringEnum<PerformanceMode>
{
    private PerformanceMode(string value) : base(value)
    {
    }

    public static readonly PerformanceMode GeneralPurpose = new("generalPurpose");

    public static readonly PerformanceMode MaxIo = new("maxIO");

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
