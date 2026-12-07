using AmazonEfs.Models;

namespace AmazonEfs.Requests.Policy;

/// <summary>
/// The inputs of the PutFileSystemPolicy operation.
/// </summary>
public sealed record PutFileSystemPolicyRequest
{
    /// <summary>
    /// The ID of the EFS file system that you want to create or update the FileSystemPolicy for.
    /// </summary>
    public required string FileSystemId { get; init; }

    public FileSystemsPolicy201521Request? Body { get; init; }
}
