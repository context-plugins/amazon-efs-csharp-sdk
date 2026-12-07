using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Whether to move files back to primary (Standard) storage after they are accessed in IA or Archive storage. Metadata operations such as listing the contents of a directory don't count as file access events.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitionToPrimaryStorageClass>))]
public sealed class TransitionToPrimaryStorageClass : OpenStringEnum<TransitionToPrimaryStorageClass>
{
    private TransitionToPrimaryStorageClass(string value) : base(value)
    {
    }

    public static readonly TransitionToPrimaryStorageClass After1Access = new("AFTER_1_ACCESS");

    public TResult Match<TResult>(Func<TResult> onAfter1Access, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == After1Access => onAfter1Access(),
            _ => otherwise(Value)
        };

    public void Match(Action onAfter1Access, Action<string> otherwise)
    {
        if (this == After1Access) onAfter1Access();
        else otherwise(Value);
    }
}
