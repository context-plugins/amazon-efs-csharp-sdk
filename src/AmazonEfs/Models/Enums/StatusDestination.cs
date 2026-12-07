using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Describes the status of the replication configuration. For more information about replication status, see Viewing replication details in the Amazon EFS User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDestination>))]
public sealed class StatusDestination : OpenStringEnum<StatusDestination>
{
    private StatusDestination(string value) : base(value)
    {
    }

    public static readonly StatusDestination Enabled = new("ENABLED");

    public static readonly StatusDestination Enabling = new("ENABLING");

    public static readonly StatusDestination Deleting = new("DELETING");

    public static readonly StatusDestination Error = new("ERROR");

    public static readonly StatusDestination Paused = new("PAUSED");

    public static readonly StatusDestination Pausing = new("PAUSING");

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
