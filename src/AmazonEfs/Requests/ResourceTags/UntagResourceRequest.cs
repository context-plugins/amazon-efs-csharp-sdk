using System.Collections.Generic;

namespace AmazonEfs.Requests.ResourceTags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// Specifies the EFS resource that you want to remove tags from.
    /// </summary>
    public required string ResourceId { get; init; }

    /// <summary>
    /// The keys of the key-value tag pairs that you want to remove from the specified EFS resource.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
