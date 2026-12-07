using AmazonEfs.Models;

namespace AmazonEfs.Requests.Filesystems;

/// <summary>
/// The inputs of the CreateFileSystem operation.
/// </summary>
public sealed record CreateFileSystemRequest
{
    public FileSystems201521Request? Body { get; init; }
}
