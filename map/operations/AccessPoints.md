<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPoints — operations

Accessor: `client.AccessPoints` · Source: `src/AmazonEfs/Api/AccessPoints.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessPoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessPoint(CreateAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccessPointDescription`
- **Result**: `Task<ApiResult<AccessPointDescription, CreateAccessPointError>> CreateAccessPointAsResult(CreateAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessPointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointLimitExceeded([NotNullWhen(true)] out AccessPointLimitExceeded? value)` [403] · `TryGetFileSystemNotFound([NotNullWhen(true)] out FileSystemNotFound? value)` [404] · `TryGetAccessPointAlreadyExists([NotNullWhen(true)] out AccessPointAlreadyExists? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessPointRequest` | `src/AmazonEfs/Requests/AccessPoints/CreateAccessPointRequest.cs` |
| `AccessPoints201521Request` | `src/AmazonEfs/Models/AccessPoints201521Request.cs` |
| `AccessPointDescription` | `src/AmazonEfs/Models/AccessPointDescription.cs` |
| `CreateAccessPointError` | `src/AmazonEfs/Errors/CreateAccessPointError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointLimitExceeded` | `src/AmazonEfs/Models/AccessPointLimitExceeded.cs` |
| `FileSystemNotFound` | `src/AmazonEfs/Models/FileSystemNotFound.cs` |
| `AccessPointAlreadyExists` | `src/AmazonEfs/Models/AccessPointAlreadyExists.cs` |
| `ThrottlingException` | `src/AmazonEfs/Models/ThrottlingException.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DeleteAccessPoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessPoint(DeleteAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AccessPointId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteAccessPointError>> DeleteAccessPointAsResult(DeleteAccessPointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessPointError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessPointRequest` | `src/AmazonEfs/Requests/AccessPoints/DeleteAccessPointRequest.cs` |
| `DeleteAccessPointError` | `src/AmazonEfs/Errors/DeleteAccessPointError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### DescribeAccessPoints

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccessPoints(DescribeAccessPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `AccessPointId` ← `AccessPointId`, `FileSystemId` ← `FileSystemId`
- **Returns**: `DescribeAccessPointsResponse`
- **Result**: `Task<ApiResult<DescribeAccessPointsResponse, DescribeAccessPointsError>> DescribeAccessPointsAsResult(DescribeAccessPointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccessPointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccessPointsRequest` | `src/AmazonEfs/Requests/AccessPoints/DescribeAccessPointsRequest.cs` |
| `DescribeAccessPointsResponse` | `src/AmazonEfs/Models/DescribeAccessPointsResponse.cs` |
| `DescribeAccessPointsError` | `src/AmazonEfs/Errors/DescribeAccessPointsError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

