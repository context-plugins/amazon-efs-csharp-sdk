using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Enum;

namespace AmazonEfs.Models.Enums;

/// <summary>
/// The status of the file system's replication overwrite protection. ENABLED – The file system cannot be used as the destination file system in a replication configuration. The file system is writeable. Replication overwrite protection is ENABLED by default. DISABLED – The file system can be used as the destination file system in a replication configuration. The file system is read-only and can only be modified by EFS replication. REPLICATING – The file system is being used as the destination file system in a replication configuration. The file system is read-only and is only modified only by EFS
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReplicationOverwriteProtectionFileSystemsProtection201521Request>))]
public sealed class ReplicationOverwriteProtectionFileSystemsProtection201521Request : OpenStringEnum<ReplicationOverwriteProtectionFileSystemsProtection201521Request>
{
    private ReplicationOverwriteProtectionFileSystemsProtection201521Request(string value) : base(value)
    {
    }

    public static readonly ReplicationOverwriteProtectionFileSystemsProtection201521Request Enabled = new("ENABLED");

    public static readonly ReplicationOverwriteProtectionFileSystemsProtection201521Request Disabled = new("DISABLED");

    public static readonly ReplicationOverwriteProtectionFileSystemsProtection201521Request Replicating = new(
        "REPLICATING");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onReplicating,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Replicating => onReplicating(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onReplicating, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Replicating) onReplicating();
        else otherwise(Value);
    }
}
