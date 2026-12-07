namespace AmazonEfs.Requests.Policy;

/// <summary>
/// The inputs of the DeleteFileSystemPolicy operation.
/// </summary>
public sealed record DeleteFileSystemPolicyRequest
{
    /// <summary>
    /// Specifies the EFS file system for which to delete the FileSystemPolicy.
    /// </summary>
    public required string FileSystemId { get; init; }
}
