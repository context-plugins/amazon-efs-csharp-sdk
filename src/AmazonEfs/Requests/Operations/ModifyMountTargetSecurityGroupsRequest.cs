using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the ModifyMountTargetSecurityGroups operation.
/// </summary>
public sealed record ModifyMountTargetSecurityGroupsRequest
{
    /// <summary>
    /// The ID of the mount target whose security groups you want to modify.
    /// </summary>
    public required string MountTargetId { get; init; }

    public MountTargetsSecurityGroups201521Request? Body { get; init; }
}
