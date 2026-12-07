using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the UpdateFileSystemProtection operation.
/// </summary>
public sealed record UpdateFileSystemProtectionRequest
{
    /// <summary>
    /// The ID of the file system to update.
    /// </summary>
    public required string FileSystemId { get; init; }

    public FileSystemsProtection201521Request? Body { get; init; }
}
