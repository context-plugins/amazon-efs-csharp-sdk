using AmazonEfs.Models;

namespace AmazonEfs.Requests.Filesystems;

/// <summary>
/// The inputs of the UpdateFileSystem operation.
/// </summary>
public sealed record UpdateFileSystemRequest
{
    /// <summary>
    /// The ID of the file system that you want to update.
    /// </summary>
    public required string FileSystemId { get; init; }

    public FileSystems201521RequestUpdateFileSystem? Body { get; init; }
}
