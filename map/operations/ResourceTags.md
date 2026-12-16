<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourceTags — operations

Accessor: `client.ResourceTags` · Source: `src/AmazonEfs/Api/ResourceTags.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonEfs/Requests/ResourceTags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonEfs/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonEfs/Errors/ListTagsForResourceError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonEfs/Requests/ResourceTags/TagResourceRequest.cs` |
| `ResourceTags201521Request` | `src/AmazonEfs/Models/ResourceTags201521Request.cs` |
| `TagResourceError` | `src/AmazonEfs/Errors/TagResourceError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceId`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequest([NotNullWhen(true)] out BadRequest? value)` [400] · `TryGetAccessPointNotFound([NotNullWhen(true)] out AccessPointNotFound? value)` [404] · `TryGetInternalServerError([NotNullWhen(true)] out InternalServerError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonEfs/Requests/ResourceTags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonEfs/Errors/UntagResourceError.cs` |
| `BadRequest` | `src/AmazonEfs/Models/BadRequest.cs` |
| `AccessPointNotFound` | `src/AmazonEfs/Models/AccessPointNotFound.cs` |
| `InternalServerError` | `src/AmazonEfs/Models/InternalServerError.cs` |

