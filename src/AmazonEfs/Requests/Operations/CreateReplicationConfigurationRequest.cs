using AmazonEfs.Models;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the CreateReplicationConfiguration operation.
/// </summary>
public sealed record CreateReplicationConfigurationRequest
{
    /// <summary>
    /// Specifies the Amazon EFS file system that you want to replicate. This file system cannot already be a source or destination file system in another replication configuration.
    /// </summary>
    public required string SourceFileSystemId { get; init; }

    public FileSystemsReplicationConfiguration201521Request? Body { get; init; }
}
