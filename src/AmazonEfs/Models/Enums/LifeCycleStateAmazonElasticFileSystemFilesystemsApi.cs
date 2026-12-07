using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// The lifecycle phase of the file system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifeCycleStateAmazonElasticFileSystemFilesystemsApi>))]
public sealed class LifeCycleStateAmazonElasticFileSystemFilesystemsApi : OpenStringEnum<LifeCycleStateAmazonElasticFileSystemFilesystemsApi>
{
    private LifeCycleStateAmazonElasticFileSystemFilesystemsApi(string value) : base(value)
    {
    }

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Creating = new("creating");

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Available = new("available");

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Updating = new("updating");

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Deleting = new("deleting");

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Deleted = new("deleted");

    public static readonly LifeCycleStateAmazonElasticFileSystemFilesystemsApi Error = new("error");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onAvailable,
        Func<TResult> onUpdating,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Available => onAvailable(),
            _ when this == Updating => onUpdating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onAvailable,
        Action onUpdating,
        Action onDeleting,
        Action onDeleted,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Available) onAvailable();
        else if (this == Updating) onUpdating();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
