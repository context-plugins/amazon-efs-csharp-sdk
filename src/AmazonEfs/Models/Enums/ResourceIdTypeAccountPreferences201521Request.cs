using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Specifies the EFS resource ID preference to set for the user's Amazon Web Services account, in the current Amazon Web Services Region, either LONG_ID (17 characters), or SHORT_ID (8 characters). Starting in October, 2021, you will receive an error when setting the account preference to SHORT_ID. Contact Amazon Web Services support if you receive an error and must use short IDs for file system and mount target resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceIdTypeAccountPreferences201521Request>))]
public sealed class ResourceIdTypeAccountPreferences201521Request : OpenStringEnum<ResourceIdTypeAccountPreferences201521Request>
{
    private ResourceIdTypeAccountPreferences201521Request(string value) : base(value)
    {
    }

    public static readonly ResourceIdTypeAccountPreferences201521Request LongId = new("LONG_ID");

    public static readonly ResourceIdTypeAccountPreferences201521Request ShortId = new("SHORT_ID");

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
