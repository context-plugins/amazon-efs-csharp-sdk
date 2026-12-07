using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Identifies the EFS resource ID preference, either LONG_ID (17 characters) or SHORT_ID (8 characters).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceIdType>))]
public sealed class ResourceIdType : OpenStringEnum<ResourceIdType>
{
    private ResourceIdType(string value) : base(value)
    {
    }

    public static readonly ResourceIdType LongId = new("LONG_ID");

    public static readonly ResourceIdType ShortId = new("SHORT_ID");

    public TResult Match<TResult>(Func<TResult> onLongId, Func<TResult> onShortId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LongId => onLongId(),
            _ when this == ShortId => onShortId(),
            _ => otherwise(Value)
        };

    public void Match(Action onLongId, Action onShortId, Action<string> otherwise)
    {
        if (this == LongId) onLongId();
        else if (this == ShortId) onShortId();
        else otherwise(Value);
    }
}
