namespace AmazonEfs.Requests.Filesystems;

/// <summary>
/// The inputs of the DescribeReplicationConfigurations operation.
/// </summary>
public sealed record DescribeReplicationConfigurationsRequest
{
    /// <summary>
    /// You can retrieve the replication configuration for a specific file system by providing its file system ID. For cross-account,cross-region replication, an account can only describe the replication configuration for a file system in its own Region.
    /// </summary>
    public string? FileSystemId { get; init; }

    /// <summary>
    /// NextToken is present if the response is paginated. You can use NextToken in a subsequent request to fetch the next page of output.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// (Optional) To limit the number of objects returned in a response, you can specify the MaxItems parameter. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
