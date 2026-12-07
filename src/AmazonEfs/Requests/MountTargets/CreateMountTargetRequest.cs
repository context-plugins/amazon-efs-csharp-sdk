using AmazonEfs.Models;

namespace AmazonEfs.Requests.MountTargets;

/// <summary>
/// The inputs of the CreateMountTarget operation.
/// </summary>
public sealed record CreateMountTargetRequest
{
    public MountTargets201521Request? Body { get; init; }
}
