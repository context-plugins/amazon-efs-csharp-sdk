using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;
using AmazonEfs.Models.Enums;

namespace AmazonEfs.Models;

public record FileSystemsProtection201521Request
{
    /// <summary>
    /// The status of the file system's replication overwrite protection. ENABLED – The file system cannot be used as the destination file system in a replication configuration. The file system is writeable. Replication overwrite protection is ENABLED by default. DISABLED – The file system can be used as the destination file system in a replication configuration. The file system is read-only and can only be modified by EFS replication. REPLICATING – The file system is being used as the destination file system in a replication configuration. The file system is read-only and is only modified only by EFS
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationOverwriteProtection")]
    public ReplicationOverwriteProtectionFileSystemsProtection201521Request? ReplicationOverwriteProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
