using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the CreateTags operation.
/// </summary>
public sealed record CreateTagsRequest
{
    /// <summary>
    /// The ID of the file system whose tags you want to modify (String). This operation modifies the tags only, not the file system.
    /// </summary>
    public required string FileSystemId { get; init; }

    public CreateTags201521Request? Body { get; init; }
}
