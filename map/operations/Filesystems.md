<!-- Generated file — do not edit; regenerated with the SDK. -->

# Filesystems — operations

Accessor: `client.Filesystems` · Source: `src/AmazonEfs/Api/Filesystems.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateFileSystem

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFileSystem(CreateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `FileSystemDescription`
- **Result**: `Task<ApiResult<FileSystemDescription, CreateFileSystemError>> CreateFileSystemAsResult(CreateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFileSystemError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemLimitExceeded([NotNullWhen(true)] out FileSystemLimitExceeded? value)` [403] · `TryGetFileSystemAlreadyExists([NotNullWhen(true)] out FileSystemAlreadyExists? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFileSystemRequest` | `src/AmazonEfs/Requests/Filesystems/CreateFileSystemRequest.cs` |
| `FileSystems201521Request` | `src/AmazonEfs/Models/FileSystems201521Request.cs` |
| `FileSystemDescription` | `src/AmazonEfs/Models/FileSystemDescription.cs` |
| `CreateFileSystemError` | `src/AmazonEfs/Errors/CreateFileSystemError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemLimitExceeded` | `src/AmazonEfs/Models/FileSystemLimitExceeded.cs` |
| `FileSystemAlreadyExists` | `src/AmazonEfs/Models/FileSystemAlreadyExists.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |
| `InsufficientThroughputCapacity` | `src/AmazonEfs/Models/InsufficientThroughputCapacity.cs` |

### DeleteFileSystem

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFileSystem(DeleteFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteFileSystemError>> DeleteFileSystemAsResult(DeleteFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFileSystemError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetFileSystemInUse([NotNullWhen(true)] out FileSystemInUse? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFileSystemRequest` | `src/AmazonEfs/Requests/Filesystems/DeleteFileSystemRequest.cs` |
| `DeleteFileSystemError` | `src/AmazonEfs/Errors/DeleteFileSystemError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `FileSystemInUse` | `src/AmazonEfs/Models/FileSystemInUse.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeFileSystems

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFileSystems(DescribeFileSystemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxItems` ← `MaxItems`, `Marker` ← `Marker`, `CreationToken` ← `CreationToken`, `FileSystemId` ← `FileSystemId`
- **Returns**: `DescribeFileSystemsResponse`
- **Result**: `Task<ApiResult<DescribeFileSystemsResponse, DescribeFileSystemsError>> DescribeFileSystemsAsResult(DescribeFileSystemsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFileSystemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFileSystemsRequest` | `src/AmazonEfs/Requests/Filesystems/DescribeFileSystemsRequest.cs` |
| `DescribeFileSystemsResponse` | `src/AmazonEfs/Models/DescribeFileSystemsResponse.cs` |
| `DescribeFileSystemsError` | `src/AmazonEfs/Errors/DescribeFileSystemsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeReplicationConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationConfigurations(DescribeReplicationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `FileSystemId` ← `FileSystemId`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `DescribeReplicationConfigurationsResponse`
- **Result**: `Task<ApiResult<DescribeReplicationConfigurationsResponse, DescribeReplicationConfigurationsError>> DescribeReplicationConfigurationsAsResult(DescribeReplicationConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationConfigurationsRequest` | `src/AmazonEfs/Requests/Filesystems/DescribeReplicationConfigurationsRequest.cs` |
| `DescribeReplicationConfigurationsResponse` | `src/AmazonEfs/Models/DescribeReplicationConfigurationsResponse.cs` |
| `DescribeReplicationConfigurationsError` | `src/AmazonEfs/Errors/DescribeReplicationConfigurationsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### UpdateFileSystem

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFileSystem(UpdateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `FileSystemDescription`
- **Result**: `Task<ApiResult<FileSystemDescription, UpdateFileSystemError>> UpdateFileSystemAsResult(UpdateFileSystemRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFileSystemError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetTooManyRequests([NotNullWhen(true)] out TooManyRequests? value)` [429] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFileSystemRequest` | `src/AmazonEfs/Requests/Filesystems/UpdateFileSystemRequest.cs` |
| `FileSystems201521RequestUpdateFileSystem` | `src/AmazonEfs/Models/FileSystems201521RequestUpdateFileSystem.cs` |
| `FileSystemDescription` | `src/AmazonEfs/Models/FileSystemDescription.cs` |
| `UpdateFileSystemError` | `src/AmazonEfs/Errors/UpdateFileSystemError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `TooManyRequests` | `src/AmazonEfs/Models/TooManyRequests.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |
| `InsufficientThroughputCapacity` | `src/AmazonEfs/Models/InsufficientThroughputCapacity.cs` |

