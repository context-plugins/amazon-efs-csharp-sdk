namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DescribeTags operation.
/// </summary>
public sealed record DescribeTagsRequest
{
    /// <summary>
    /// The ID of the file system whose tag set you want to retrieve.
    /// </summary>
    public required string FileSystemId { get; init; }

    /// <summary>
    /// (Optional) The maximum number of file system tags to return in the response. Currently, this number is automatically set to 100, and other values are ignored. The response is paginated at 100 per page if you have more than 100 tags.
    /// </summary>
    public int? MaxItems { get; init; }

    /// <summary>
    /// (Optional) An opaque pagination token returned from a previous DescribeTags operation (String). If present, it specifies to continue the list from where the previous call left off.
    /// </summary>
    public string? Marker { get; init; }
}
