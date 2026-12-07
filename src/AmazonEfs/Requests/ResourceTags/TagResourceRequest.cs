using AmazonEfs.Models;

namespace AmazonEfs.Requests.ResourceTags;

/// <summary>
/// The inputs of the TagResource operation.
/// </summary>
public sealed record TagResourceRequest
{
    /// <summary>
    /// The ID specifying the EFS resource that you want to create a tag for.
    /// </summary>
    public required string ResourceId { get; init; }

    public ResourceTags201521Request? Body { get; init; }
}
