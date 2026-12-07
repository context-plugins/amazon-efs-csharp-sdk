namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeBackupPolicy operation.
/// </summary>
public sealed record DescribeBackupPolicyRequest
{
    /// <summary>
    /// Specifies which EFS file system for which to retrieve the BackupPolicy.
    /// </summary>
    public required string FileSystemId { get; init; }
}
