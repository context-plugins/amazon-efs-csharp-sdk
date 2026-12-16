# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEfsClient](src/AmazonEfs/AmazonEfsClient.cs)

## AccessPoints

> Source: [AccessPoints](src/AmazonEfs/Api/AccessPoints.cs)

<details>
<summary><code>Task&lt;AccessPointDescription&gt; CreateAccessPoint(CreateAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an EFS access point. An access point is an application-specific view into an EFS file system that applies an operating system user and group, and a file system path, to any file system request made through the access point. The operating system user and group override any identity information provided by the NFS client. The file system path is exposed as the access point's root directory. Applications using the access point can only access data in the application's own directory and any subdirectories. A file system can have a maximum of 10,000 access points unless you request an increase. To learn more, see Mounting a file system using EFS access points. If multiple requests to create access points on the same file system are sent in quick succession, and the file system is near the limit of access points, you may experience a throttling response for these requests. This is to ensure that the file system does not exceed the stated access point limit. This operation requires permissions for the elasticfilesystem:CreateAccessPoint action. Access points can be tagged on creation. If tags are specified in the creation action, IAM performs additional authorization on the elasti

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPoints.CreateAccessPoint(new CreateAccessPointRequest());
    // TODO: Handle 'response' of type AccessPointDescription
}
catch (ApiException<CreateAccessPointError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPoints.CreateAccessPointAsResult(new CreateAccessPointRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AccessPointDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessPointRequest](src/AmazonEfs/Requests/AccessPoints/CreateAccessPointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AccessPointDescription](src/AmazonEfs/Models/AccessPointDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[CreateAccessPointError](src/AmazonEfs/Errors/CreateAccessPointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AccessPointDescription, CreateAccessPointError&gt;&gt; CreateAccessPointAsResult(CreateAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteAccessPoint(DeleteAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified access point. After deletion is complete, new clients can no longer connect to the access points. Clients connected to the access point at the time of deletion will continue to function until they terminate their connection. This operation requires permissions for the elasticfilesystem:DeleteAccessPoint action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPoints.DeleteAccessPoint(new DeleteAccessPointRequest
    {
        AccessPointId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAccessPointError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPoints.DeleteAccessPointAsResult(new DeleteAccessPointRequest
{
    AccessPointId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessPointRequest](src/AmazonEfs/Requests/AccessPoints/DeleteAccessPointRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessPointError](src/AmazonEfs/Errors/DeleteAccessPointError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteAccessPointError&gt;&gt; DeleteAccessPointAsResult(DeleteAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccessPointsResponse&gt; DescribeAccessPoints(DescribeAccessPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the description of a specific Amazon EFS access point if the AccessPointId is provided. If you provide an EFS FileSystemId, it returns descriptions of all access points for that file system. You can provide either an AccessPointId or a FileSystemId in the request, but not both. This operation requires permissions for the elasticfilesystem:DescribeAccessPoints action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessPoints.DescribeAccessPoints(new DescribeAccessPointsRequest());
    // TODO: Handle 'response' of type DescribeAccessPointsResponse
}
catch (ApiException<DescribeAccessPointsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessPoints.DescribeAccessPointsAsResult(new DescribeAccessPointsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAccessPointsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAccessPointsRequest](src/AmazonEfs/Requests/AccessPoints/DescribeAccessPointsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccessPointsResponse](src/AmazonEfs/Models/DescribeAccessPointsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeAccessPointsError](src/AmazonEfs/Errors/DescribeAccessPointsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAccessPointsResponse, DescribeAccessPointsError&gt;&gt; DescribeAccessPointsAsResult(DescribeAccessPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Filesystems

> Source: [Filesystems](src/AmazonEfs/Api/Filesystems.cs)

<details>
<summary><code>Task&lt;FileSystemDescription&gt; CreateFileSystem(CreateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new, empty file system. The operation requires a creation token in the request that Amazon EFS uses to ensure idempotent creation (calling the operation with same creation token has no effect). If a file system does not currently exist that is owned by the caller's Amazon Web Services account with the specified creation token, this operation does the following: Creates a new, empty file system. The file system will have an Amazon EFS assigned ID, and an initial lifecycle state creating. Returns with the description of the created file system. Otherwise, this operation returns a FileSystemAlreadyExists error with the ID of the existing file system. For basic use cases, you can use a randomly generated UUID for the creation token. The idempotent operation allows you to retry a CreateFileSystem call without risk of creating an extra file system. This can happen when an initial call fails in a way that leaves it uncertain whether or not a file system was actually created. An example might be that a transport level timeout occurred or your connection was reset. As long as you use the same creation token, if the initial call had succeeded in creating a file system, the client c

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filesystems.CreateFileSystem(new CreateFileSystemRequest());
    // TODO: Handle 'response' of type FileSystemDescription
}
catch (ApiException<CreateFileSystemError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filesystems.CreateFileSystemAsResult(new CreateFileSystemRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileSystemDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFileSystemRequest](src/AmazonEfs/Requests/Filesystems/CreateFileSystemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileSystemDescription](src/AmazonEfs/Models/FileSystemDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[CreateFileSystemError](src/AmazonEfs/Errors/CreateFileSystemError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileSystemDescription, CreateFileSystemError&gt;&gt; CreateFileSystemAsResult(CreateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteFileSystem(DeleteFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a file system, permanently severing access to its contents. Upon return, the file system no longer exists and you can't access any contents of the deleted file system. You need to manually delete mount targets attached to a file system before you can delete an EFS file system. This step is performed for you when you use the Amazon Web Services console to delete a file system. You cannot delete a file system that is part of an EFS replication configuration. You need to delete the replication configuration first. You can't delete a file system that is in use. That is, if the file system has any mount targets, you must first delete them. For more information, see DescribeMountTargets and DeleteMountTarget. The DeleteFileSystem call returns while the file system state is still deleting. You can check the file system deletion status by calling the DescribeFileSystems operation, which returns a list of file systems in your account. If you pass file system ID or creation token for the deleted file system, the DescribeFileSystems returns a 404 FileSystemNotFound error. This operation requires permissions for the elasticfilesystem:DeleteFileSystem action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filesystems.DeleteFileSystem(new DeleteFileSystemRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteFileSystemError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filesystems.DeleteFileSystemAsResult(new DeleteFileSystemRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFileSystemRequest](src/AmazonEfs/Requests/Filesystems/DeleteFileSystemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteFileSystemError](src/AmazonEfs/Errors/DeleteFileSystemError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteFileSystemError&gt;&gt; DeleteFileSystemAsResult(DeleteFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFileSystemsResponse&gt; DescribeFileSystems(DescribeFileSystemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the description of a specific Amazon EFS file system if either the file system CreationToken or the FileSystemId is provided. Otherwise, it returns descriptions of all file systems owned by the caller's Amazon Web Services account in the Amazon Web Services Region of the endpoint that you're calling. When retrieving all file system descriptions, you can optionally specify the MaxItems parameter to limit the number of descriptions in a response. This number is automatically set to 100. If more file system descriptions remain, Amazon EFS returns a NextMarker, an opaque token, in the response. In this case, you should send a subsequent request with the Marker request parameter set to the value of NextMarker. To retrieve a list of your file system descriptions, this operation is used in an iterative process, where DescribeFileSystems is called first without the Marker and then the operation continues to call it with the Marker parameter set to the value of the NextMarker from the previous response until the response has no NextMarker. The order of file systems returned in the response of one DescribeFileSystems call and the order of file systems returned across the responses of

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filesystems.DescribeFileSystems(new DescribeFileSystemsRequest());
    // TODO: Handle 'response' of type DescribeFileSystemsResponse
}
catch (ApiException<DescribeFileSystemsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filesystems.DescribeFileSystemsAsResult(new DescribeFileSystemsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFileSystemsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFileSystemsRequest](src/AmazonEfs/Requests/Filesystems/DescribeFileSystemsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFileSystemsResponse](src/AmazonEfs/Models/DescribeFileSystemsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeFileSystemsError](src/AmazonEfs/Errors/DescribeFileSystemsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFileSystemsResponse, DescribeFileSystemsError&gt;&gt; DescribeFileSystemsAsResult(DescribeFileSystemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeReplicationConfigurationsResponse&gt; DescribeReplicationConfigurations(DescribeReplicationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the replication configuration for a specific file system. If a file system is not specified, all of the replication configurations for the Amazon Web Services account in an Amazon Web Services Region are retrieved.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filesystems.DescribeReplicationConfigurations(
        new DescribeReplicationConfigurationsRequest());
    // TODO: Handle 'response' of type DescribeReplicationConfigurationsResponse
}
catch (ApiException<DescribeReplicationConfigurationsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filesystems.DescribeReplicationConfigurationsAsResult(
    new DescribeReplicationConfigurationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeReplicationConfigurationsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationConfigurationsRequest](src/AmazonEfs/Requests/Filesystems/DescribeReplicationConfigurationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeReplicationConfigurationsResponse](src/AmazonEfs/Models/DescribeReplicationConfigurationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationConfigurationsError](src/AmazonEfs/Errors/DescribeReplicationConfigurationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeReplicationConfigurationsResponse, DescribeReplicationConfigurationsError&gt;&gt; DescribeReplicationConfigurationsAsResult(DescribeReplicationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileSystemDescription&gt; UpdateFileSystem(UpdateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the throughput mode or the amount of provisioned throughput of an existing file system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Filesystems.UpdateFileSystem(new UpdateFileSystemRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type FileSystemDescription
}
catch (ApiException<UpdateFileSystemError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Filesystems.UpdateFileSystemAsResult(new UpdateFileSystemRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileSystemDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFileSystemRequest](src/AmazonEfs/Requests/Filesystems/UpdateFileSystemRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileSystemDescription](src/AmazonEfs/Models/FileSystemDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[UpdateFileSystemError](src/AmazonEfs/Errors/UpdateFileSystemError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileSystemDescription, UpdateFileSystemError&gt;&gt; UpdateFileSystemAsResult(UpdateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MountTargets

> Source: [MountTargets](src/AmazonEfs/Api/MountTargets.cs)

<details>
<summary><code>Task&lt;MountTargetDescription&gt; CreateMountTarget(CreateMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a mount target for a file system. You can then mount the file system on EC2 instances by using the mount target. You can create one mount target in each Availability Zone in your VPC. All EC2 instances in a VPC within a given Availability Zone share a single mount target for a given file system. If you have multiple subnets in an Availability Zone, you create a mount target in one of the subnets. EC2 instances do not need to be in the same subnet as the mount target in order to access their file system. You can create only one mount target for a One Zone file system. You must create that mount target in the same Availability Zone in which the file system is located. Use the AvailabilityZoneName and AvailabiltyZoneId properties in the DescribeFileSystems response object to get this information. Use the subnetId associated with the file system's Availability Zone when creating the mount target. For more information, see Amazon EFS: How it Works. To create a mount target for a file system, the file system's lifecycle state must be available. For more information, see DescribeFileSystems. In the request, provide the following: The file system ID for which you are creating the m

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MountTargets.CreateMountTarget(new CreateMountTargetRequest
    {
        Body = new MountTargets201521Request { FileSystemId = "fs-01234567", SubnetId = "subnet-1234abcd" },
    });
    // TODO: Handle 'response' of type MountTargetDescription
}
catch (ApiException<CreateMountTargetError> ex)
{
    if (ex.Error.TryGetAvailabilityZonesMismatch(out var error))
    {
        // TODO: Handle 'error' of type AvailabilityZonesMismatch
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MountTargets.CreateMountTargetAsResult(new CreateMountTargetRequest
{
    Body = new MountTargets201521Request { FileSystemId = "fs-01234567", SubnetId = "subnet-1234abcd" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type MountTargetDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAvailabilityZonesMismatch(out var payload))
    {
        // TODO: Handle 'payload' of type AvailabilityZonesMismatch
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateMountTargetRequest](src/AmazonEfs/Requests/MountTargets/CreateMountTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[MountTargetDescription](src/AmazonEfs/Models/MountTargetDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[CreateMountTargetError](src/AmazonEfs/Errors/CreateMountTargetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;MountTargetDescription, CreateMountTargetError&gt;&gt; CreateMountTargetAsResult(CreateMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteMountTarget(DeleteMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified mount target. This operation forcibly breaks any mounts of the file system by using the mount target that is being deleted, which might disrupt instances or applications using those mounts. To avoid applications getting cut off abruptly, you might consider unmounting any mounts of the mount target, if feasible. The operation also deletes the associated network interface. Uncommitted writes might be lost, but breaking a mount target using this operation does not corrupt the file system itself. The file system you created remains. You can mount an EC2 instance in your VPC by using another mount target. This operation requires permissions for the following action on the file system: elasticfilesystem:DeleteMountTarget The DeleteMountTarget call returns while the mount target state is still deleting. You can check the mount target deletion by calling the DescribeMountTargets operation, which returns a list of mount target descriptions for the given file system. The operation also requires permissions for the following Amazon EC2 action on the mount target's network interface: ec2:DeleteNetworkInterface

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MountTargets.DeleteMountTarget(new DeleteMountTargetRequest
    {
        MountTargetId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteMountTargetError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MountTargets.DeleteMountTargetAsResult(new DeleteMountTargetRequest
{
    MountTargetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteMountTargetRequest](src/AmazonEfs/Requests/MountTargets/DeleteMountTargetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteMountTargetError](src/AmazonEfs/Errors/DeleteMountTargetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteMountTargetError&gt;&gt; DeleteMountTargetAsResult(DeleteMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeMountTargetsResponse&gt; DescribeMountTargets(DescribeMountTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the descriptions of all the current mount targets, or a specific mount target, for a file system. When requesting all of the current mount targets, the order of mount targets returned in the response is unspecified. This operation requires permissions for the elasticfilesystem:DescribeMountTargets action, on either the file system ID that you specify in FileSystemId, or on the file system of the mount target that you specify in MountTargetId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MountTargets.DescribeMountTargets(new DescribeMountTargetsRequest());
    // TODO: Handle 'response' of type DescribeMountTargetsResponse
}
catch (ApiException<DescribeMountTargetsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MountTargets.DescribeMountTargetsAsResult(new DescribeMountTargetsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeMountTargetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMountTargetsRequest](src/AmazonEfs/Requests/MountTargets/DescribeMountTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMountTargetsResponse](src/AmazonEfs/Models/DescribeMountTargetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeMountTargetsError](src/AmazonEfs/Errors/DescribeMountTargetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeMountTargetsResponse, DescribeMountTargetsError&gt;&gt; DescribeMountTargetsAsResult(DescribeMountTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEfs/Api/Operations.cs)

<details>
<summary><code>Task&lt;ReplicationConfigurationDescription&gt; CreateReplicationConfiguration(CreateReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a replication conﬁguration to either a new or existing EFS file system. For more information, see Amazon EFS replication in the Amazon EFS User Guide. The replication configuration specifies the following: Source file system – The EFS file system that you want to replicate. Destination file system – The destination file system to which the source file system is replicated. There can only be one destination file system in a replication configuration. A file system can be part of only one replication configuration. The destination parameters for the replication configuration depend on whether you are replicating to a new file system or to an existing file system, and if you are replicating across Amazon Web Services accounts. See DestinationToCreate for more information. This operation requires permissions for the elasticfilesystem:CreateReplicationConfiguration action. Additionally, other permissions are required depending on how you are replicating file systems. For more information, see Required permissions for replication in the Amazon EFS User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateReplicationConfiguration(new CreateReplicationConfigurationRequest
    {
        SourceFileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type ReplicationConfigurationDescription
}
catch (ApiException<CreateReplicationConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateReplicationConfigurationAsResult(new CreateReplicationConfigurationRequest
{
    SourceFileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ReplicationConfigurationDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationConfigurationRequest](src/AmazonEfs/Requests/Operations/CreateReplicationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ReplicationConfigurationDescription](src/AmazonEfs/Models/ReplicationConfigurationDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationConfigurationError](src/AmazonEfs/Errors/CreateReplicationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ReplicationConfigurationDescription, CreateReplicationConfigurationError&gt;&gt; CreateReplicationConfigurationAsResult(CreateReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CreateTags(CreateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

DEPRECATED - CreateTags is deprecated and not maintained. To create tags for EFS resources, use the API action. Creates or overwrites tags associated with a file system. Each tag is a key-value pair. If a tag key specified in the request already exists on the file system, this operation overwrites its value with the value provided in the request. If you add the Name tag to your file system, Amazon EFS returns it in the response to the DescribeFileSystems operation. This operation requires permission for the elasticfilesystem:CreateTags action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.CreateTags(new CreateTagsRequest
    {
        FileSystemId = "some example string",
        Body = new CreateTags201521Request { Tags = [new Tag { Key = "Name", Value = "MyFileSystem" }] },
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CreateTagsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CreateTagsAsResult(new CreateTagsRequest
{
    FileSystemId = "some example string",
    Body = new CreateTags201521Request { Tags = [new Tag { Key = "Name", Value = "MyFileSystem" }] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTagsRequest](src/AmazonEfs/Requests/Operations/CreateTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[CreateTagsError](src/AmazonEfs/Errors/CreateTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CreateTagsError&gt;&gt; CreateTagsAsResult(CreateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteReplicationConfiguration(DeleteReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a replication configuration. Deleting a replication configuration ends the replication process. After a replication configuration is deleted, the destination file system becomes Writeable and its replication overwrite protection is re-enabled. For more information, see Delete a replication configuration. This operation requires permissions for the elasticfilesystem:DeleteReplicationConfiguration action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteReplicationConfiguration(new DeleteReplicationConfigurationRequest
    {
        SourceFileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteReplicationConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteReplicationConfigurationAsResult(new DeleteReplicationConfigurationRequest
{
    SourceFileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationConfigurationRequest](src/AmazonEfs/Requests/Operations/DeleteReplicationConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationConfigurationError](src/AmazonEfs/Errors/DeleteReplicationConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteReplicationConfigurationError&gt;&gt; DeleteReplicationConfigurationAsResult(DeleteReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteTags(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

DEPRECATED - DeleteTags is deprecated and not maintained. To remove tags from EFS resources, use the API action. Deletes the specified tags from a file system. If the DeleteTags request includes a tag key that doesn't exist, Amazon EFS ignores it and doesn't cause an error. For more information about tags and related restrictions, see Tag restrictions in the Billing and Cost Management User Guide. This operation requires permissions for the elasticfilesystem:DeleteTags action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DeleteTags(new DeleteTagsRequest
    {
        FileSystemId = "some example string",
        Body = new DeleteTags201521Request { TagKeys = ["Name"] },
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteTagsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteTagsAsResult(new DeleteTagsRequest
{
    FileSystemId = "some example string",
    Body = new DeleteTags201521Request { TagKeys = ["Name"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTagsRequest](src/AmazonEfs/Requests/Operations/DeleteTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteTagsError](src/AmazonEfs/Errors/DeleteTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteTagsError&gt;&gt; DeleteTagsAsResult(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeAccountPreferencesResponse&gt; DescribeAccountPreferences(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the account preferences settings for the Amazon Web Services account associated with the user making the request, in the current Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeAccountPreferences();
    // TODO: Handle 'response' of type DescribeAccountPreferencesResponse
}
catch (ApiException<DescribeAccountPreferencesError> ex)
{
    if (ex.Error.TryGetInternalServerError(out var error))
    {
        // TODO: Handle 'error' of type InternalServerError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeAccountPreferencesAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeAccountPreferencesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInternalServerError(out var payload))
    {
        // TODO: Handle 'payload' of type InternalServerError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeAccountPreferencesResponse](src/AmazonEfs/Models/DescribeAccountPreferencesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeAccountPreferencesError](src/AmazonEfs/Errors/DescribeAccountPreferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeAccountPreferencesResponse, DescribeAccountPreferencesError&gt;&gt; DescribeAccountPreferencesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BackupPolicyDescription&gt; DescribeBackupPolicy(DescribeBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the backup policy for the specified EFS file system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeBackupPolicy(new DescribeBackupPolicyRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type BackupPolicyDescription
}
catch (ApiException<DescribeBackupPolicyError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeBackupPolicyAsResult(new DescribeBackupPolicyRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BackupPolicyDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeBackupPolicyRequest](src/AmazonEfs/Requests/Operations/DescribeBackupPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BackupPolicyDescription](src/AmazonEfs/Models/BackupPolicyDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeBackupPolicyError](src/AmazonEfs/Errors/DescribeBackupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BackupPolicyDescription, DescribeBackupPolicyError&gt;&gt; DescribeBackupPolicyAsResult(DescribeBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LifecycleConfigurationDescription&gt; DescribeLifecycleConfiguration(DescribeLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current LifecycleConfiguration object for the specified EFS file system. Lifecycle management uses the LifecycleConfiguration object to identify when to move files between storage classes. For a file system without a LifecycleConfiguration object, the call returns an empty array in the response. This operation requires permissions for the elasticfilesystem:DescribeLifecycleConfiguration operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeLifecycleConfiguration(new DescribeLifecycleConfigurationRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type LifecycleConfigurationDescription
}
catch (ApiException<DescribeLifecycleConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeLifecycleConfigurationAsResult(new DescribeLifecycleConfigurationRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type LifecycleConfigurationDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeLifecycleConfigurationRequest](src/AmazonEfs/Requests/Operations/DescribeLifecycleConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LifecycleConfigurationDescription](src/AmazonEfs/Models/LifecycleConfigurationDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeLifecycleConfigurationError](src/AmazonEfs/Errors/DescribeLifecycleConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;LifecycleConfigurationDescription, DescribeLifecycleConfigurationError&gt;&gt; DescribeLifecycleConfigurationAsResult(DescribeLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeMountTargetSecurityGroupsResponse&gt; DescribeMountTargetSecurityGroups(DescribeMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the security groups currently in effect for a mount target. This operation requires that the network interface of the mount target has been created and the lifecycle state of the mount target is not deleted. This operation requires permissions for the following actions: elasticfilesystem:DescribeMountTargetSecurityGroups action on the mount target's file system. ec2:DescribeNetworkInterfaceAttribute action on the mount target's network interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeMountTargetSecurityGroups(
        new DescribeMountTargetSecurityGroupsRequest { MountTargetId = "some example string" });
    // TODO: Handle 'response' of type DescribeMountTargetSecurityGroupsResponse
}
catch (ApiException<DescribeMountTargetSecurityGroupsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeMountTargetSecurityGroupsAsResult(
    new DescribeMountTargetSecurityGroupsRequest { MountTargetId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeMountTargetSecurityGroupsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeMountTargetSecurityGroupsRequest](src/AmazonEfs/Requests/Operations/DescribeMountTargetSecurityGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeMountTargetSecurityGroupsResponse](src/AmazonEfs/Models/DescribeMountTargetSecurityGroupsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeMountTargetSecurityGroupsError](src/AmazonEfs/Errors/DescribeMountTargetSecurityGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeMountTargetSecurityGroupsResponse, DescribeMountTargetSecurityGroupsError&gt;&gt; DescribeMountTargetSecurityGroupsAsResult(DescribeMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeTagsResponse&gt; DescribeTags(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

DEPRECATED - The DescribeTags action is deprecated and not maintained. To view tags associated with EFS resources, use the ListTagsForResource API action. Returns the tags associated with a file system. The order of tags returned in the response of one DescribeTags call and the order of tags returned across the responses of a multiple-call iteration (when using pagination) is unspecified. This operation requires permissions for the elasticfilesystem:DescribeTags action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeTags(new DescribeTagsRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeTagsResponse
}
catch (ApiException<DescribeTagsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeTagsAsResult(new DescribeTagsRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeTagsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTagsRequest](src/AmazonEfs/Requests/Operations/DescribeTagsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeTagsResponse](src/AmazonEfs/Models/DescribeTagsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeTagsError](src/AmazonEfs/Errors/DescribeTagsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeTagsResponse, DescribeTagsError&gt;&gt; DescribeTagsAsResult(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; ModifyMountTargetSecurityGroups(ModifyMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the set of security groups in effect for a mount target. When you create a mount target, Amazon EFS also creates a new network interface. For more information, see CreateMountTarget. This operation replaces the security groups in effect for the network interface associated with a mount target, with the SecurityGroups provided in the request. This operation requires that the network interface of the mount target has been created and the lifecycle state of the mount target is not deleted. The operation requires permissions for the following actions: elasticfilesystem:ModifyMountTargetSecurityGroups action on the mount target's file system. ec2:ModifyNetworkInterfaceAttribute action on the mount target's network interface.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ModifyMountTargetSecurityGroups(new ModifyMountTargetSecurityGroupsRequest
    {
        MountTargetId = "some example string",
        Body = new MountTargetsSecurityGroups201521Request { SecurityGroups = ["sg-abcd1234"] },
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<ModifyMountTargetSecurityGroupsError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyMountTargetSecurityGroupsAsResult(new ModifyMountTargetSecurityGroupsRequest
{
    MountTargetId = "some example string",
    Body = new MountTargetsSecurityGroups201521Request { SecurityGroups = ["sg-abcd1234"] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyMountTargetSecurityGroupsRequest](src/AmazonEfs/Requests/Operations/ModifyMountTargetSecurityGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[ModifyMountTargetSecurityGroupsError](src/AmazonEfs/Errors/ModifyMountTargetSecurityGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, ModifyMountTargetSecurityGroupsError&gt;&gt; ModifyMountTargetSecurityGroupsAsResult(ModifyMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAccountPreferencesResponse&gt; PutAccountPreferences(PutAccountPreferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this operation to set the account preference in the current Amazon Web Services Region to use long 17 character (63 bit) or short 8 character (32 bit) resource IDs for new EFS file system and mount target resources. All existing resource IDs are not affected by any changes you make. You can set the ID preference during the opt-in period as EFS transitions to long resource IDs. For more information, see Managing Amazon EFS resource IDs. Starting in October, 2021, you will receive an error if you try to set the account preference to use the short 8 character format resource ID. Contact Amazon Web Services support if you receive an error and must use short IDs for file system and mount target resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutAccountPreferences(new PutAccountPreferencesRequest());
    // TODO: Handle 'response' of type PutAccountPreferencesResponse
}
catch (ApiException<PutAccountPreferencesError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutAccountPreferencesAsResult(new PutAccountPreferencesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type PutAccountPreferencesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAccountPreferencesRequest](src/AmazonEfs/Requests/Operations/PutAccountPreferencesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAccountPreferencesResponse](src/AmazonEfs/Models/PutAccountPreferencesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[PutAccountPreferencesError](src/AmazonEfs/Errors/PutAccountPreferencesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;PutAccountPreferencesResponse, PutAccountPreferencesError&gt;&gt; PutAccountPreferencesAsResult(PutAccountPreferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BackupPolicyDescription&gt; PutBackupPolicy(PutBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the file system's backup policy. Use this action to start or stop automatic backups of the file system.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutBackupPolicy(new PutBackupPolicyRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type BackupPolicyDescription
}
catch (ApiException<PutBackupPolicyError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutBackupPolicyAsResult(new PutBackupPolicyRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BackupPolicyDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutBackupPolicyRequest](src/AmazonEfs/Requests/Operations/PutBackupPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BackupPolicyDescription](src/AmazonEfs/Models/BackupPolicyDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[PutBackupPolicyError](src/AmazonEfs/Errors/PutBackupPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BackupPolicyDescription, PutBackupPolicyError&gt;&gt; PutBackupPolicyAsResult(PutBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;LifecycleConfigurationDescription&gt; PutLifecycleConfiguration(PutLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use this action to manage storage for your file system. A LifecycleConfiguration consists of one or more LifecyclePolicy objects that define the following: TransitionToIA – When to move files in the file system from primary storage (Standard storage class) into the Infrequent Access (IA) storage. TransitionToArchive – When to move files in the file system from their current storage class (either IA or Standard storage) into the Archive storage. File systems cannot transition into Archive storage before transitioning into IA storage. Therefore, TransitionToArchive must either not be set or must be later than TransitionToIA. The Archive storage class is available only for file systems that use the Elastic throughput mode and the General Purpose performance mode. TransitionToPrimaryStorageClass – Whether to move files in the file system back to primary storage (Standard storage class) after they are accessed in IA or Archive storage. For more information, see Managing file system storage. Each Amazon EFS file system supports one lifecycle configuration, which applies to all files in the file system. If a LifecycleConfiguration object already exists for the specified file system, a Put

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutLifecycleConfiguration(new PutLifecycleConfigurationRequest
    {
        FileSystemId = "some example string",
        Body = new FileSystemsLifecycleConfiguration201521Request
        {
            LifecyclePolicies = [new LifecyclePolicy { TransitionToIa = TransitionToIa.After30Days }],
        },
    });
    // TODO: Handle 'response' of type LifecycleConfigurationDescription
}
catch (ApiException<PutLifecycleConfigurationError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PutLifecycleConfigurationAsResult(new PutLifecycleConfigurationRequest
{
    FileSystemId = "some example string",
    Body = new FileSystemsLifecycleConfiguration201521Request
    {
        LifecyclePolicies = [new LifecyclePolicy { TransitionToIa = TransitionToIa.After30Days }],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type LifecycleConfigurationDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLifecycleConfigurationRequest](src/AmazonEfs/Requests/Operations/PutLifecycleConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[LifecycleConfigurationDescription](src/AmazonEfs/Models/LifecycleConfigurationDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[PutLifecycleConfigurationError](src/AmazonEfs/Errors/PutLifecycleConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;LifecycleConfigurationDescription, PutLifecycleConfigurationError&gt;&gt; PutLifecycleConfigurationAsResult(PutLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileSystemProtectionDescription&gt; UpdateFileSystemProtection(UpdateFileSystemProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates protection on the file system. This operation requires permissions for the elasticfilesystem:UpdateFileSystemProtection action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateFileSystemProtection(new UpdateFileSystemProtectionRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type FileSystemProtectionDescription
}
catch (ApiException<UpdateFileSystemProtectionError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.UpdateFileSystemProtectionAsResult(new UpdateFileSystemProtectionRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileSystemProtectionDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFileSystemProtectionRequest](src/AmazonEfs/Requests/Operations/UpdateFileSystemProtectionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileSystemProtectionDescription](src/AmazonEfs/Models/FileSystemProtectionDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[UpdateFileSystemProtectionError](src/AmazonEfs/Errors/UpdateFileSystemProtectionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileSystemProtectionDescription, UpdateFileSystemProtectionError&gt;&gt; UpdateFileSystemProtectionAsResult(UpdateFileSystemProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policy

> Source: [Policy](src/AmazonEfs/Api/Policy.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteFileSystemPolicy(DeleteFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the FileSystemPolicy for the specified file system. The default FileSystemPolicy goes into effect once the existing policy is deleted. For more information about the default file system policy, see Using Resource-based Policies with EFS. This operation requires permissions for the elasticfilesystem:DeleteFileSystemPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DeleteFileSystemPolicy(new DeleteFileSystemPolicyRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteFileSystemPolicyError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.DeleteFileSystemPolicyAsResult(new DeleteFileSystemPolicyRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFileSystemPolicyRequest](src/AmazonEfs/Requests/Policy/DeleteFileSystemPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DeleteFileSystemPolicyError](src/AmazonEfs/Errors/DeleteFileSystemPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteFileSystemPolicyError&gt;&gt; DeleteFileSystemPolicyAsResult(DeleteFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileSystemPolicyDescription&gt; DescribeFileSystemPolicy(DescribeFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the FileSystemPolicy for the specified EFS file system. This operation requires permissions for the elasticfilesystem:DescribeFileSystemPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.DescribeFileSystemPolicy(new DescribeFileSystemPolicyRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type FileSystemPolicyDescription
}
catch (ApiException<DescribeFileSystemPolicyError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.DescribeFileSystemPolicyAsResult(new DescribeFileSystemPolicyRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileSystemPolicyDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFileSystemPolicyRequest](src/AmazonEfs/Requests/Policy/DescribeFileSystemPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileSystemPolicyDescription](src/AmazonEfs/Models/FileSystemPolicyDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[DescribeFileSystemPolicyError](src/AmazonEfs/Errors/DescribeFileSystemPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileSystemPolicyDescription, DescribeFileSystemPolicyError&gt;&gt; DescribeFileSystemPolicyAsResult(DescribeFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;FileSystemPolicyDescription&gt; PutFileSystemPolicy(PutFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies an Amazon EFS FileSystemPolicy to an Amazon EFS file system. A file system policy is an IAM resource-based policy and can contain multiple policy statements. A file system always has exactly one file system policy, which can be the default policy or an explicit policy set or updated using this API operation. EFS file system policies have a 20,000 character limit. When an explicit policy is set, it overrides the default policy. For more information about the default file system policy, see Default EFS file system policy. EFS file system policies have a 20,000 character limit. This operation requires permissions for the elasticfilesystem:PutFileSystemPolicy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Policy.PutFileSystemPolicy(new PutFileSystemPolicyRequest
    {
        FileSystemId = "some example string",
    });
    // TODO: Handle 'response' of type FileSystemPolicyDescription
}
catch (ApiException<PutFileSystemPolicyError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policy.PutFileSystemPolicyAsResult(new PutFileSystemPolicyRequest
{
    FileSystemId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type FileSystemPolicyDescription
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutFileSystemPolicyRequest](src/AmazonEfs/Requests/Policy/PutFileSystemPolicyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[FileSystemPolicyDescription](src/AmazonEfs/Models/FileSystemPolicyDescription.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[PutFileSystemPolicyError](src/AmazonEfs/Errors/PutFileSystemPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;FileSystemPolicyDescription, PutFileSystemPolicyError&gt;&gt; PutFileSystemPolicyAsResult(PutFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourceTags

> Source: [ResourceTags](src/AmazonEfs/Api/ResourceTags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags for a top-level EFS resource. You must provide the ID of the resource that you want to retrieve the tags for. This operation requires permissions for the elasticfilesystem:DescribeAccessPoints action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceTags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceId = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceTags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonEfs/Requests/ResourceTags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonEfs/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEfs/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a tag for an EFS resource. You can create tags for EFS file systems and access points using this API operation. This operation requires permissions for the elasticfilesystem:TagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceTags.TagResource(new TagResourceRequest { ResourceId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceTags.TagResourceAsResult(new TagResourceRequest
{
    ResourceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonEfs/Requests/ResourceTags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEfs/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an EFS resource. You can remove tags from EFS file systems and access points using this API operation. This operation requires permissions for the elasticfilesystem:UntagResource action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ResourceTags.UntagResource(new UntagResourceRequest
    {
        ResourceId = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetBadRequest(out var error))
    {
        // TODO: Handle 'error' of type BadRequest
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ResourceTags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceId = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetBadRequest(out var payload))
    {
        // TODO: Handle 'payload' of type BadRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonEfs/Requests/ResourceTags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonEfs/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEfs/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

