using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// Describes the status of the file system's backup policy. ENABLED – EFS is automatically backing up the file system. ENABLING – EFS is turning on automatic backups for the file system. DISABLED – Automatic back ups are turned off for the file system. DISABLING – EFS is turning off automatic backups for the file system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticFileSystemOperationsApi>))]
public sealed class StatusAmazonElasticFileSystemOperationsApi : OpenStringEnum<StatusAmazonElasticFileSystemOperationsApi>
{
    private StatusAmazonElasticFileSystemOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticFileSystemOperationsApi Enabled = new("ENABLED");

    public static readonly StatusAmazonElasticFileSystemOperationsApi Enabling = new("ENABLING");

    public static readonly StatusAmazonElasticFileSystemOperationsApi Disabled = new("DISABLED");

    public static readonly StatusAmazonElasticFileSystemOperationsApi Disabling = new("DISABLING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onEnabling,
        Func<TResult> onDisabled,
        Func<TResult> onDisabling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Disabling => onDisabling(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onEnabling,
        Action onDisabled,
        Action onDisabling,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Enabling) onEnabling();
        else if (this == Disabled) onDisabled();
        else if (this == Disabling) onDisabling();
        else otherwise(Value);
    }
}
