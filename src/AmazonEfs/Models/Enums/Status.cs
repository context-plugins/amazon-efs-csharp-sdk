using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Describes the status of the replication configuration. For more information about replication status, see Viewing replication details in the Amazon EFS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Enabled = new("ENABLED");

    public static readonly Status Enabling = new("ENABLING");

    public static readonly Status Deleting = new("DELETING");

    public static readonly Status Error = new("ERROR");

    public static readonly Status Paused = new("PAUSED");

    public static readonly Status Pausing = new("PAUSING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onEnabling,
        Func<TResult> onDeleting,
        Func<TResult> onError,
        Func<TResult> onPaused,
        Func<TResult> onPausing,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Deleting => onDeleting(),
            _ when this == Error => onError(),
            _ when this == Paused => onPaused(),
            _ when this == Pausing => onPausing(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onEnabling,
        Action onDeleting,
        Action onError,
        Action onPaused,
        Action onPausing,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Enabling) onEnabling();
        else if (this == Deleting) onDeleting();
        else if (this == Error) onError();
        else if (this == Paused) onPaused();
        else if (this == Pausing) onPausing();
        else otherwise(Value);
    }
}
