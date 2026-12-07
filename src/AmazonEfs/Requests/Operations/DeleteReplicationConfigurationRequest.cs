using AmazonEfs.Models.Enums;

namespace AmazonEfs.Requests.Operations;

/// <summary>
/// The inputs of the DeleteReplicationConfiguration operation.
/// </summary>
public sealed record DeleteReplicationConfigurationRequest
{
    /// <summary>
    /// The ID of the source file system in the replication configuration.
    /// </summary>
    public required string SourceFileSystemId { get; init; }

    /// <summary>
    /// When replicating across Amazon Web Services accounts or across Amazon Web Services Regions, Amazon EFS deletes the replication configuration from both the source and destination account or Region (ALL_CONFIGURATIONS) by default. If there's a configuration or permissions issue that prevents Amazon EFS from deleting the replication configuration from both sides, you can use the LOCAL_CONFIGURATION_ONLY mode to delete the replication configuration from only the local side (the account or Region from which the delete is performed). Only use the LOCAL_CONFIGURATION_ONLY mode in the case that Amazon
    /// </summary>
    public DeletionMode? DeletionMode { get; init; }
}
