using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the PutAccountPreferences operation.
/// </summary>
public sealed record PutAccountPreferencesRequest
{
    public AccountPreferences201521Request? Body { get; init; }
}
