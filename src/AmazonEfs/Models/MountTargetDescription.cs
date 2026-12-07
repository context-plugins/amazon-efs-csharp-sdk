using System;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Models;
using AmazonEfs.Models.Enums;

namespace AmazonEfs.Models;

public record MountTargetDescription
{
    /// <summary>
    /// Amazon Web Services account ID that owns the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// System-assigned mount target ID.
    /// </summary>
    [JsonPropertyName("MountTargetId")]
    public required string MountTargetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the file system for which the mount target is intended.
    /// </summary>
    [JsonPropertyName("FileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the mount target's subnet.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lifecycle state of the mount target.
    /// </summary>
    [JsonPropertyName("LifeCycleState")]
    public required LifeCycleStateAmazonElasticFileSystemMountTargetsApi LifeCycleState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Address at which the file system can be mounted by using the mount target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpAddress")]
    public string? IpAddress { get; init; }

    /// <summary>
    /// The IPv6 address for the mount target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Address")]
    public string? Ipv6Address { get; init; }

    /// <summary>
    /// The ID of the network interface that Amazon EFS created when it created the mount target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceId")]
    public string? NetworkInterfaceId { get; init; }

    /// <summary>
    /// The unique and consistent identifier of the Availability Zone that the mount target resides in. For example, use1-az1 is an AZ ID for the us-east-1 Region and it has the same location in every Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The name of the Availability Zone in which the mount target is located. Availability Zones are independently mapped to names for each Amazon Web Services account. For example, the Availability Zone us-east-1a for your Amazon Web Services account might not be the same location as us-east-1a for another Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneName")]
    public string? AvailabilityZoneName { get; init; }

    /// <summary>
    /// The virtual private cloud (VPC) ID that the mount target is configured in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
