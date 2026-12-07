using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEfs.Core.Extensions;
using AmazonEfs.Core.Models;
using AmazonEfs.Models.Enums;

namespace AmazonEfs.Models;

public record FileSystemDescription
{
    /// <summary>
    /// The Amazon Web Services account that created the file system.
    /// </summary>
    [JsonPropertyName("OwnerId")]
    public required string OwnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The opaque string specified in the request.
    /// </summary>
    [JsonPropertyName("CreationToken")]
    public required string CreationToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the file system, assigned by Amazon EFS.
    /// </summary>
    [JsonPropertyName("FileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the EFS file system, in the format arn:aws:elasticfilesystem:region:account-id:file-system/file-system-id . Example with sample data: arn:aws:elasticfilesystem:us-west-2:1111333322228888:file-system/fs-01234567
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemArn")]
    public string? FileSystemArn { get; init; }

    /// <summary>
    /// The time that the file system was created, in seconds (since 1970-01-01T00:00:00Z).
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The lifecycle phase of the file system.
    /// </summary>
    [JsonPropertyName("LifeCycleState")]
    public required LifeCycleStateAmazonElasticFileSystemFilesystemsApi LifeCycleState
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can add tags to a file system, including a Name tag. For more information, see CreateFileSystem. If the file system has a Name tag, Amazon EFS returns the value in this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The current number of mount targets that the file system has. For more information, see CreateMountTarget.
    /// </summary>
    [JsonPropertyName("NumberOfMountTargets")]
    public required int NumberOfMountTargets { get; init; }

    [JsonPropertyName("SizeInBytes")]
    public required FileSystemSize SizeInBytes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The performance mode of the file system.
    /// </summary>
    [JsonPropertyName("PerformanceMode")]
    public required PerformanceMode PerformanceMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Boolean value that, if true, indicates that the file system is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The ID of an KMS key used to protect the encrypted file system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// Displays the file system's throughput mode. For more information, see Throughput modes in the Amazon EFS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThroughputMode")]
    public ThroughputMode? ThroughputMode { get; init; }

    /// <summary>
    /// The amount of provisioned throughput, measured in MiBps, for the file system. Valid for file systems using ThroughputMode set to provisioned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisionedThroughputInMibps")]
    public double? ProvisionedThroughputInMibps { get; init; }

    /// <summary>
    /// Describes the Amazon Web Services Availability Zone in which the file system is located, and is valid only for One Zone file systems. For more information, see Using EFS storage classes in the Amazon EFS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneName")]
    public string? AvailabilityZoneName { get; init; }

    /// <summary>
    /// The unique and consistent identifier of the Availability Zone in which the file system is located, and is valid only for One Zone file systems. For example, use1-az1 is an Availability Zone ID for the us-east-1 Amazon Web Services Region, and it has the same location in every Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The tags associated with the file system, presented as an array of Tag objects.
    /// </summary>
    [JsonPropertyName("Tags")]
    public required IReadOnlyList<Tag> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileSystemProtection")]
    public FileSystemProtectionDescription? FileSystemProtection { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FileSystemDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && CreationToken.ValueEquals(other.CreationToken)
            && FileSystemId.ValueEquals(other.FileSystemId)
            && FileSystemArn.ValueEquals(other.FileSystemArn)
            && CreationTime.ValueEquals(other.CreationTime)
            && LifeCycleState.ValueEquals(other.LifeCycleState)
            && Name.ValueEquals(other.Name)
            && NumberOfMountTargets.ValueEquals(other.NumberOfMountTargets)
            && SizeInBytes.ValueEquals(other.SizeInBytes)
            && PerformanceMode.ValueEquals(other.PerformanceMode)
            && Encrypted.ValueEquals(other.Encrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && ThroughputMode.ValueEquals(other.ThroughputMode)
            && ProvisionedThroughputInMibps.ValueEquals(other.ProvisionedThroughputInMibps)
            && AvailabilityZoneName.ValueEquals(other.AvailabilityZoneName)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && Tags.ValueEquals(other.Tags)
            && FileSystemProtection.ValueEquals(other.FileSystemProtection)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(CreationToken);
        hash.AddValue(FileSystemId);
        hash.AddValue(FileSystemArn);
        hash.AddValue(CreationTime);
        hash.AddValue(LifeCycleState);
        hash.AddValue(Name);
        hash.AddValue(NumberOfMountTargets);
        hash.AddValue(SizeInBytes);
        hash.AddValue(PerformanceMode);
        hash.AddValue(Encrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(ThroughputMode);
        hash.AddValue(ProvisionedThroughputInMibps);
        hash.AddValue(AvailabilityZoneName);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(Tags);
        hash.AddValue(FileSystemProtection);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
