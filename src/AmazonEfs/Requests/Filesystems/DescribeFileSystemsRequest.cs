namespace AmazonEfs.Requests.Filesystems;

/// <summary>
/// The inputs of the DescribeFileSystems operation.
/// </summary>
public sealed record DescribeFileSystemsRequest
{
    /// <summary>
    /// (Optional) Specifies the maximum number of file systems to return in the response (integer). This number is automatically set to 100. The response is paginated at 100 per page if you have more than 100 file systems.
    /// </summary>
    public int? MaxItems { get; init; }

    /// <summary>
    /// (Optional) Opaque pagination token returned from a previous DescribeFileSystems operation (String). If present, specifies to continue the list from where the returning call had left off.
    /// </summary>
    public string? Marker { get; init; }

    /// <summary>
    /// (Optional) Restricts the list to the file system with this creation token (String). You specify a creation token when you create an Amazon EFS file system.
    /// </summary>
    public string? CreationToken { get; init; }

    /// <summary>
    /// (Optional) ID of the file system whose description you want to retrieve (String).
    /// </summary>
    public string? FileSystemId { get; init; }
}
