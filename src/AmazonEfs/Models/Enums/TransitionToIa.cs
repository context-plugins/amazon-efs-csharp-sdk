using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// The number of days after files were last accessed in primary storage (the Standard storage class) at which to move them to Infrequent Access (IA) storage. Metadata operations such as listing the contents of a directory don't count as file access events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitionToIa>))]
public sealed class TransitionToIa : OpenStringEnum<TransitionToIa>
{
    private TransitionToIa(string value) : base(value)
    {
    }

    public static readonly TransitionToIa After7Days = new("AFTER_7_DAYS");

    public static readonly TransitionToIa After14Days = new("AFTER_14_DAYS");

    public static readonly TransitionToIa After30Days = new("AFTER_30_DAYS");

    public static readonly TransitionToIa After60Days = new("AFTER_60_DAYS");

    public static readonly TransitionToIa After90Days = new("AFTER_90_DAYS");

    public static readonly TransitionToIa After1Day = new("AFTER_1_DAY");

    public static readonly TransitionToIa After180Days = new("AFTER_180_DAYS");

    public static readonly TransitionToIa After270Days = new("AFTER_270_DAYS");

    public static readonly TransitionToIa After365Days = new("AFTER_365_DAYS");

    public TResult Match<TResult>(Func<TResult> onAfter7Days,
        Func<TResult> onAfter14Days,
        Func<TResult> onAfter30Days,
        Func<TResult> onAfter60Days,
        Func<TResult> onAfter90Days,
        Func<TResult> onAfter1Day,
        Func<TResult> onAfter180Days,
        Func<TResult> onAfter270Days,
        Func<TResult> onAfter365Days,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == After7Days => onAfter7Days(),
            _ when this == After14Days => onAfter14Days(),
            _ when this == After30Days => onAfter30Days(),
            _ when this == After60Days => onAfter60Days(),
            _ when this == After90Days => onAfter90Days(),
            _ when this == After1Day => onAfter1Day(),
            _ when this == After180Days => onAfter180Days(),
            _ when this == After270Days => onAfter270Days(),
            _ when this == After365Days => onAfter365Days(),
            _ => otherwise(Value)
        };

    public void Match(Action onAfter7Days,
        Action onAfter14Days,
        Action onAfter30Days,
        Action onAfter60Days,
        Action onAfter90Days,
        Action onAfter1Day,
        Action onAfter180Days,
        Action onAfter270Days,
        Action onAfter365Days,
        Action<string> otherwise)
    {
        if (this == After7Days) onAfter7Days();
        else if (this == After14Days) onAfter14Days();
        else if (this == After30Days) onAfter30Days();
        else if (this == After60Days) onAfter60Days();
        else if (this == After90Days) onAfter90Days();
        else if (this == After1Day) onAfter1Day();
        else if (this == After180Days) onAfter180Days();
        else if (this == After270Days) onAfter270Days();
        else if (this == After365Days) onAfter365Days();
        else otherwise(Value);
    }
}
