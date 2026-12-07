namespace AmazonEfs.Requests.Policy;

/// <summary>
/// The inputs of the DescribeFileSystemPolicy operation.
/// </summary>
public sealed record DescribeFileSystemPolicyRequest
{
    /// <summary>
    /// Specifies which EFS file system to retrieve the FileSystemPolicy for.
    /// </summary>
    public required string FileSystemId { get; init; }
}
