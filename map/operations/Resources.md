<!-- Generated file — do not edit; regenerated with the SDK. -->

# Resources — operations

Accessor: `client.Resources` · Source: `src/AmazonFirewallManager/Api/Resources.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchAssociateResource

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateResource(BatchAssociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchAssociateResourceError>> BatchAssociateResourceAsResult(BatchAssociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateResourceOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/BatchAssociateResourceOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceResourcesApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceResourcesApi.cs` |
| `BatchAssociateResourceError` | `src/AmazonFirewallManager/Errors/BatchAssociateResourceError.cs` |

### BatchDisassociateResource

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateResource(BatchDisassociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchDisassociateResourceError>> BatchDisassociateResourceAsResult(BatchDisassociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateResourceOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/BatchDisassociateResourceOperationRequest.cs` |
| `XAmzTargetBatchDisassociateResource` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetBatchDisassociateResource.cs` |
| `BatchDisassociateResourceError` | `src/AmazonFirewallManager/Errors/BatchDisassociateResourceError.cs` |

### ListResourceSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceSets(ListResourceSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListResourceSetsError>> ListResourceSetsAsResult(ListResourceSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResourceSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceSetsOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/ListResourceSetsOperationRequest.cs` |
| `XAmzTargetListResourceSets` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListResourceSets.cs` |
| `ListResourceSetsError` | `src/AmazonFirewallManager/Errors/ListResourceSetsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonFirewallManager/Errors/ListTagsForResourceError.cs` |

### PutResourceSet

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourceSet(PutResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutResourceSetError>> PutResourceSetAsResult(PutResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourceSetOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/PutResourceSetOperationRequest.cs` |
| `XAmzTargetPutResourceSet` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutResourceSet.cs` |
| `PutResourceSetError` | `src/AmazonFirewallManager/Errors/PutResourceSetError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonFirewallManager/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonFirewallManager/Requests/Resources/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonFirewallManager/Errors/UntagResourceError.cs` |

