using AmazonEfs.Models;

namespace AmazonEfs.Requests.AccessPoints;

/// <summary>
/// The inputs of the CreateAccessPoint operation.
/// </summary>
public sealed record CreateAccessPointRequest
{
    public AccessPoints201521Request? Body { get; init; }
}
