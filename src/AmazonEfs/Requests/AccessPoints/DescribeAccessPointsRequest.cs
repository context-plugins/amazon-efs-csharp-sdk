namespace AmazonEfs.Requests.AccessPoints;

/// <summary>
/// The inputs of the DescribeAccessPoints operation.
/// </summary>
public sealed record DescribeAccessPointsRequest
{
    /// <summary>
    /// (Optional) When retrieving all access points for a file system, you can optionally specify the MaxItems parameter to limit the number of objects returned in a response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// NextToken is present if the response is paginated. You can use NextMarker in the subsequent request to fetch the next page of access point descriptions.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// (Optional) Specifies an EFS access point to describe in the response; mutually exclusive with FileSystemId.
    /// </summary>
    public string? AccessPointId { get; init; }

    /// <summary>
    /// (Optional) If you provide a FileSystemId, EFS returns all access points for that file system; mutually exclusive with AccessPointId.
    /// </summary>
    public string? FileSystemId { get; init; }
}
