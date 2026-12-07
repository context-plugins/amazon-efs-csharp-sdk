using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Resource>))]
public sealed class Resource : OpenStringEnum<Resource>
{
    private Resource(string value) : base(value)
    {
    }

    public static readonly Resource FileSystem = new("FILE_SYSTEM");

    public static readonly Resource MountTarget = new("MOUNT_TARGET");

    public TResult Match<TResult>(Func<TResult> onFileSystem,
        Func<TResult> onMountTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FileSystem => onFileSystem(),
            _ when this == MountTarget => onMountTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onFileSystem, Action onMountTarget, Action<string> otherwise)
    {
        if (this == FileSystem) onFileSystem();
        else if (this == MountTarget) onMountTarget();
        else otherwise(Value);
    }
}
