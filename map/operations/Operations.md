<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEfs/Api/Operations.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateReplicationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationConfiguration(CreateReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SourceFileSystemId`
- **Returns**: `ReplicationConfigurationDescription`
- **Result**: `Task<ApiResult<ReplicationConfigurationDescription, CreateReplicationConfigurationError>> CreateReplicationConfigurationAsResult(CreateReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemLimitExceeded([NotNullWhen(true)] out FileSystemLimitExceeded? value)` [403] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationConfigurationRequest` | `src/AmazonEfs/Requests/Operations/CreateReplicationConfigurationRequest.cs` |
| `FileSystemsReplicationConfiguration201521Request` | `src/AmazonEfs/Models/FileSystemsReplicationConfiguration201521Request.cs` |
| `ReplicationConfigurationDescription` | `src/AmazonEfs/Models/ReplicationConfigurationDescription.cs` |
| `CreateReplicationConfigurationError` | `src/AmazonEfs/Errors/CreateReplicationConfigurationError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemLimitExceeded` | `src/AmazonEfs/Models/FileSystemLimitExceeded.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `ConflictException` | `src/AmazonEfs/Models/ConflictException.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |
| `InsufficientThroughputCapacity` | `src/AmazonEfs/Models/InsufficientThroughputCapacity.cs` |

### CreateTags

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTags(CreateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CreateTagsError>> CreateTagsAsResult(CreateTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTagsRequest` | `src/AmazonEfs/Requests/Operations/CreateTagsRequest.cs` |
| `CreateTags201521Request` | `src/AmazonEfs/Models/CreateTags201521Request.cs` |
| `CreateTagsError` | `src/AmazonEfs/Errors/CreateTagsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DeleteReplicationConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationConfiguration(DeleteReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SourceFileSystemId`
- **Query params (wire ← C#)**: `deletionMode` ← `DeletionMode`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteReplicationConfigurationError>> DeleteReplicationConfigurationAsResult(DeleteReplicationConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationConfigurationRequest` | `src/AmazonEfs/Requests/Operations/DeleteReplicationConfigurationRequest.cs` |
| `DeletionMode` | `src/AmazonEfs/Models/Enums/DeletionMode.cs` |
| `DeleteReplicationConfigurationError` | `src/AmazonEfs/Errors/DeleteReplicationConfigurationError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DeleteTags

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTags(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteTagsError>> DeleteTagsAsResult(DeleteTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTagsRequest` | `src/AmazonEfs/Requests/Operations/DeleteTagsRequest.cs` |
| `DeleteTags201521Request` | `src/AmazonEfs/Models/DeleteTags201521Request.cs` |
| `DeleteTagsError` | `src/AmazonEfs/Errors/DeleteTagsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeAccountPreferences

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountPreferences(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeAccountPreferencesResponse`
- **Result**: `Task<ApiResult<DescribeAccountPreferencesResponse, DescribeAccountPreferencesError>> DescribeAccountPreferencesAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccountPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountPreferencesResponse` | `src/AmazonEfs/Models/DescribeAccountPreferencesResponse.cs` |
| `DescribeAccountPreferencesError` | `src/AmazonEfs/Errors/DescribeAccountPreferencesError.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeBackupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeBackupPolicy(DescribeBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `BackupPolicyDescription`
- **Result**: `Task<ApiResult<BackupPolicyDescription, DescribeBackupPolicyError>> DescribeBackupPolicyAsResult(DescribeBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeBackupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeBackupPolicyRequest` | `src/AmazonEfs/Requests/Operations/DescribeBackupPolicyRequest.cs` |
| `BackupPolicyDescription` | `src/AmazonEfs/Models/BackupPolicyDescription.cs` |
| `DescribeBackupPolicyError` | `src/AmazonEfs/Errors/DescribeBackupPolicyError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeLifecycleConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLifecycleConfiguration(DescribeLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `LifecycleConfigurationDescription`
- **Result**: `Task<ApiResult<LifecycleConfigurationDescription, DescribeLifecycleConfigurationError>> DescribeLifecycleConfigurationAsResult(DescribeLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLifecycleConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLifecycleConfigurationRequest` | `src/AmazonEfs/Requests/Operations/DescribeLifecycleConfigurationRequest.cs` |
| `LifecycleConfigurationDescription` | `src/AmazonEfs/Models/LifecycleConfigurationDescription.cs` |
| `DescribeLifecycleConfigurationError` | `src/AmazonEfs/Errors/DescribeLifecycleConfigurationError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeMountTargetSecurityGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMountTargetSecurityGroups(DescribeMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MountTargetId`
- **Returns**: `DescribeMountTargetSecurityGroupsResponse`
- **Result**: `Task<ApiResult<DescribeMountTargetSecurityGroupsResponse, DescribeMountTargetSecurityGroupsError>> DescribeMountTargetSecurityGroupsAsResult(DescribeMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMountTargetSecurityGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetMountTargetNotFound([NotNullWhen(true)] out MountTargetNotFound? value)` [404] · `TryGetIncorrectMountTargetState([NotNullWhen(true)] out IncorrectMountTargetState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMountTargetSecurityGroupsRequest` | `src/AmazonEfs/Requests/Operations/DescribeMountTargetSecurityGroupsRequest.cs` |
| `DescribeMountTargetSecurityGroupsResponse` | `src/AmazonEfs/Models/DescribeMountTargetSecurityGroupsResponse.cs` |
| `DescribeMountTargetSecurityGroupsError` | `src/AmazonEfs/Errors/DescribeMountTargetSecurityGroupsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `MountTargetNotFound` | `src/AmazonEfs/Models/MountTargetNotFound.cs` |
| `IncorrectMountTargetState` | `src/AmazonEfs/Models/IncorrectMountTargetState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeTags

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTags(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Query params (wire ← C#)**: `MaxItems` ← `MaxItems`, `Marker` ← `Marker`
- **Returns**: `DescribeTagsResponse`
- **Result**: `Task<ApiResult<DescribeTagsResponse, DescribeTagsError>> DescribeTagsAsResult(DescribeTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTagsRequest` | `src/AmazonEfs/Requests/Operations/DescribeTagsRequest.cs` |
| `DescribeTagsResponse` | `src/AmazonEfs/Models/DescribeTagsResponse.cs` |
| `DescribeTagsError` | `src/AmazonEfs/Errors/DescribeTagsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### ModifyMountTargetSecurityGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyMountTargetSecurityGroups(ModifyMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MountTargetId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, ModifyMountTargetSecurityGroupsError>> ModifyMountTargetSecurityGroupsAsResult(ModifyMountTargetSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyMountTargetSecurityGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetMountTargetNotFound([NotNullWhen(true)] out MountTargetNotFound? value)` [404] · `TryGetIncorrectMountTargetState([NotNullWhen(true)] out IncorrectMountTargetState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyMountTargetSecurityGroupsRequest` | `src/AmazonEfs/Requests/Operations/ModifyMountTargetSecurityGroupsRequest.cs` |
| `MountTargetsSecurityGroups201521Request` | `src/AmazonEfs/Models/MountTargetsSecurityGroups201521Request.cs` |
| `ModifyMountTargetSecurityGroupsError` | `src/AmazonEfs/Errors/ModifyMountTargetSecurityGroupsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `MountTargetNotFound` | `src/AmazonEfs/Models/MountTargetNotFound.cs` |
| `IncorrectMountTargetState` | `src/AmazonEfs/Models/IncorrectMountTargetState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### PutAccountPreferences

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountPreferences(PutAccountPreferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutAccountPreferencesResponse`
- **Result**: `Task<ApiResult<PutAccountPreferencesResponse, PutAccountPreferencesError>> PutAccountPreferencesAsResult(PutAccountPreferencesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccountPreferencesError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountPreferencesRequest` | `src/AmazonEfs/Requests/Operations/PutAccountPreferencesRequest.cs` |
| `AccountPreferences201521Request` | `src/AmazonEfs/Models/AccountPreferences201521Request.cs` |
| `PutAccountPreferencesResponse` | `src/AmazonEfs/Models/PutAccountPreferencesResponse.cs` |
| `PutAccountPreferencesError` | `src/AmazonEfs/Errors/PutAccountPreferencesError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### PutBackupPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutBackupPolicy(PutBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `BackupPolicyDescription`
- **Result**: `Task<ApiResult<BackupPolicyDescription, PutBackupPolicyError>> PutBackupPolicyAsResult(PutBackupPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutBackupPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutBackupPolicyRequest` | `src/AmazonEfs/Requests/Operations/PutBackupPolicyRequest.cs` |
| `FileSystemsBackupPolicy201521Request` | `src/AmazonEfs/Models/FileSystemsBackupPolicy201521Request.cs` |
| `BackupPolicyDescription` | `src/AmazonEfs/Models/BackupPolicyDescription.cs` |
| `PutBackupPolicyError` | `src/AmazonEfs/Errors/PutBackupPolicyError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### PutLifecycleConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutLifecycleConfiguration(PutLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `LifecycleConfigurationDescription`
- **Result**: `Task<ApiResult<LifecycleConfigurationDescription, PutLifecycleConfigurationError>> PutLifecycleConfigurationAsResult(PutLifecycleConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLifecycleConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLifecycleConfigurationRequest` | `src/AmazonEfs/Requests/Operations/PutLifecycleConfigurationRequest.cs` |
| `FileSystemsLifecycleConfiguration201521Request` | `src/AmazonEfs/Models/FileSystemsLifecycleConfiguration201521Request.cs` |
| `LifecycleConfigurationDescription` | `src/AmazonEfs/Models/LifecycleConfigurationDescription.cs` |
| `PutLifecycleConfigurationError` | `src/AmazonEfs/Errors/PutLifecycleConfigurationError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### UpdateFileSystemProtection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFileSystemProtection(UpdateFileSystemProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `FileSystemProtectionDescription`
- **Result**: `Task<ApiResult<FileSystemProtectionDescription, UpdateFileSystemProtectionError>> UpdateFileSystemProtectionAsResult(UpdateFileSystemProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFileSystemProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetTooManyRequests([NotNullWhen(true)] out TooManyRequests? value)` [429] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetInsufficientThroughputCapacity([NotNullWhen(true)] out InsufficientThroughputCapacity? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFileSystemProtectionRequest` | `src/AmazonEfs/Requests/Operations/UpdateFileSystemProtectionRequest.cs` |
| `FileSystemsProtection201521Request` | `src/AmazonEfs/Models/FileSystemsProtection201521Request.cs` |
| `FileSystemProtectionDescription` | `src/AmazonEfs/Models/FileSystemProtectionDescription.cs` |
| `UpdateFileSystemProtectionError` | `src/AmazonEfs/Errors/UpdateFileSystemProtectionError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `TooManyRequests` | `src/AmazonEfs/Models/TooManyRequests.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |
| `InsufficientThroughputCapacity` | `src/AmazonEfs/Models/InsufficientThroughputCapacity.cs` |

