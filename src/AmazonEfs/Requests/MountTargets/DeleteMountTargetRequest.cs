namespace AmazonEfs.Requests.MountTargets;

/// <summary>
/// The inputs of the DeleteMountTarget operation.
/// </summary>
public sealed record DeleteMountTargetRequest
{
    /// <summary>
    /// The ID of the mount target to delete (String).
    /// </summary>
    public required string MountTargetId { get; init; }
}
