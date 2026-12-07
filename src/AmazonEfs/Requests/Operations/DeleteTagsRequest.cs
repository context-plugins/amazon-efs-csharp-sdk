using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DeleteTags operation.
/// </summary>
public sealed record DeleteTagsRequest
{
    /// <summary>
    /// The ID of the file system whose tags you want to delete (String).
    /// </summary>
    public required string FileSystemId { get; init; }

    public DeleteTags201521Request? Body { get; init; }
}
