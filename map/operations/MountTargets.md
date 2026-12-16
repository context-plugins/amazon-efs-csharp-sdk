<!-- Generated file — do not edit; regenerated with the SDK. -->

# MountTargets — operations

Accessor: `client.MountTargets` · Source: `src/AmazonEfs/Api/MountTargets.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMountTarget

- **Auth**: `options.Sigv4`
- **Signature**: `CreateMountTarget(CreateMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MountTargetDescription`
- **Result**: `Task<ApiResult<MountTargetDescription, CreateMountTargetError>> CreateMountTargetAsResult(CreateMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMountTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetAvailabilityZonesMismatch([NotNullWhen(true)] out AvailabilityZonesMismatch? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMountTargetRequest` | `src/AmazonEfs/Requests/MountTargets/CreateMountTargetRequest.cs` |
| `MountTargets201521Request` | `src/AmazonEfs/Models/MountTargets201521Request.cs` |
| `MountTargetDescription` | `src/AmazonEfs/Models/MountTargetDescription.cs` |
| `CreateMountTargetError` | `src/AmazonEfs/Errors/CreateMountTargetError.cs` |
| `AvailabilityZonesMismatch` | `src/AmazonEfs/Models/AvailabilityZonesMismatch.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DeleteMountTarget

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMountTarget(DeleteMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MountTargetId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteMountTargetError>> DeleteMountTargetAsResult(DeleteMountTargetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMountTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetMountTargetNotFound([NotNullWhen(true)] out MountTargetNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetDependencyTimeout([NotNullWhen(true)] out DependencyTimeout? value)` [504] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMountTargetRequest` | `src/AmazonEfs/Requests/MountTargets/DeleteMountTargetRequest.cs` |
| `DeleteMountTargetError` | `src/AmazonEfs/Errors/DeleteMountTargetError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `MountTargetNotFound` | `src/AmazonEfs/Models/MountTargetNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |
| `DependencyTimeout` | `src/AmazonEfs/Models/DependencyTimeout.cs` |

### DescribeMountTargets

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMountTargets(DescribeMountTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxItems` ← `MaxItems`, `Marker` ← `Marker`, `FileSystemId` ← `FileSystemId`, `MountTargetId` ← `MountTargetId`, `AccessPointId` ← `AccessPointId`
- **Returns**: `DescribeMountTargetsResponse`
- **Result**: `Task<ApiResult<DescribeMountTargetsResponse, DescribeMountTargetsError>> DescribeMountTargetsAsResult(DescribeMountTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMountTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMountTargetsRequest` | `src/AmazonEfs/Requests/MountTargets/DescribeMountTargetsRequest.cs` |
| `DescribeMountTargetsResponse` | `src/AmazonEfs/Models/DescribeMountTargetsResponse.cs` |
| `DescribeMountTargetsError` | `src/AmazonEfs/Errors/DescribeMountTargetsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

