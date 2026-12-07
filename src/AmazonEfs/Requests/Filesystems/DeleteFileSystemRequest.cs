namespace AmazonEfs.Requests.Filesystems;

/// <summary>
/// The inputs of the DeleteFileSystem operation.
/// </summary>
public sealed record DeleteFileSystemRequest
{
    /// <summary>
    /// The ID of the file system you want to delete.
    /// </summary>
    public required string FileSystemId { get; init; }
}
