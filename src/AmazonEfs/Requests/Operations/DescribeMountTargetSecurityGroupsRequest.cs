namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeMountTargetSecurityGroups operation.
/// </summary>
public sealed record DescribeMountTargetSecurityGroupsRequest
{
    /// <summary>
    /// The ID of the mount target whose security groups you want to retrieve.
    /// </summary>
    public required string MountTargetId { get; init; }
}
