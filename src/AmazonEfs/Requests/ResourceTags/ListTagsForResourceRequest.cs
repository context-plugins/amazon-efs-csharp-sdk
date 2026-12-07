namespace AmazonEfs.Requests.ResourceTags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// Specifies the EFS resource you want to retrieve tags for. You can retrieve tags for EFS file systems and access points using this API endpoint.
    /// </summary>
    public required string ResourceId { get; init; }

    /// <summary>
    /// (Optional) Specifies the maximum number of tag objects to return in the response. The default value is 100.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// (Optional) You can use NextToken in a subsequent request to fetch the next page of access point descriptions if the response payload was paginated.
    /// </summary>
    public string? NextToken { get; init; }
}
