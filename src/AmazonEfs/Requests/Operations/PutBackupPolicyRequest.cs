using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the PutBackupPolicy operation.
/// </summary>
public sealed record PutBackupPolicyRequest
{
    /// <summary>
    /// Specifies which EFS file system to update the backup policy for.
    /// </summary>
    public required string FileSystemId { get; init; }

    public FileSystemsBackupPolicy201521Request? Body { get; init; }
}
