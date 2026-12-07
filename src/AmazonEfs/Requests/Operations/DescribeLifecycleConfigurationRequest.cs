namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeLifecycleConfiguration operation.
/// </summary>
public sealed record DescribeLifecycleConfigurationRequest
{
    /// <summary>
    /// The ID of the file system whose LifecycleConfiguration object you want to retrieve (String).
    /// </summary>
    public required string FileSystemId { get; init; }
}
