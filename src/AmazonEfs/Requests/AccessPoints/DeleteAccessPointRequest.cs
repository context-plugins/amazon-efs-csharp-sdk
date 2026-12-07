namespace AmazonEfs.Requests.AccessPoints;

/// <summary>
/// The inputs of the DeleteAccessPoint operation.
/// </summary>
public sealed record DeleteAccessPointRequest
{
    /// <summary>
    /// The ID of the access point that you want to delete.
    /// </summary>
    public required string AccessPointId { get; init; }
}
