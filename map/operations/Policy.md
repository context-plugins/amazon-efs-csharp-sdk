<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/AmazonEfs/Api/Policy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteFileSystemPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFileSystemPolicy(DeleteFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteFileSystemPolicyError>> DeleteFileSystemPolicyAsResult(DeleteFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFileSystemPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFileSystemPolicyRequest` | `src/AmazonEfs/Requests/Policy/DeleteFileSystemPolicyRequest.cs` |
| `DeleteFileSystemPolicyError` | `src/AmazonEfs/Errors/DeleteFileSystemPolicyError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeFileSystemPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFileSystemPolicy(DescribeFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `FileSystemPolicyDescription`
- **Result**: `Task<ApiResult<FileSystemPolicyDescription, DescribeFileSystemPolicyError>> DescribeFileSystemPolicyAsResult(DescribeFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFileSystemPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFileSystemPolicyRequest` | `src/AmazonEfs/Requests/Policy/DescribeFileSystemPolicyRequest.cs` |
| `FileSystemPolicyDescription` | `src/AmazonEfs/Models/FileSystemPolicyDescription.cs` |
| `DescribeFileSystemPolicyError` | `src/AmazonEfs/Errors/DescribeFileSystemPolicyError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### PutFileSystemPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutFileSystemPolicy(PutFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileSystemId`
- **Returns**: `FileSystemPolicyDescription`
- **Result**: `Task<ApiResult<FileSystemPolicyDescription, PutFileSystemPolicyError>> PutFileSystemPolicyAsResult(PutFileSystemPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutFileSystemPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetIncorrectFileSystemLifeCycleState([NotNullWhen(true)] out IncorrectFileSystemLifeCycleState? value)` [409] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutFileSystemPolicyRequest` | `src/AmazonEfs/Requests/Policy/PutFileSystemPolicyRequest.cs` |
| `FileSystemsPolicy201521Request` | `src/AmazonEfs/Models/FileSystemsPolicy201521Request.cs` |
| `FileSystemPolicyDescription` | `src/AmazonEfs/Models/FileSystemPolicyDescription.cs` |
| `PutFileSystemPolicyError` | `src/AmazonEfs/Errors/PutFileSystemPolicyError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `IncorrectFileSystemLifeCycleState` | `src/AmazonEfs/Models/IncorrectFileSystemLifeCycleState.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

