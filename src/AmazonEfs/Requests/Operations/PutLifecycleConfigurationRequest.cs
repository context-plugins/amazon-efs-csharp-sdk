using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the PutLifecycleConfiguration operation.
/// </summary>
public sealed record PutLifecycleConfigurationRequest
{
    /// <summary>
    /// The ID of the file system for which you are creating the LifecycleConfiguration object (String).
    /// </summary>
    public required string FileSystemId { get; init; }

    public FileSystemsLifecycleConfiguration201521Request? Body { get; init; }
}
