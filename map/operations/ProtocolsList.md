<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProtocolsList — operations

Accessor: `client.ProtocolsList` · Source: `src/AmazonFirewallManager/Api/ProtocolsList.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteProtocolsList

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProtocolsList(DeleteProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteProtocolsListError>> DeleteProtocolsListAsResult(DeleteProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProtocolsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProtocolsListOperationRequest` | `src/AmazonFirewallManager/Requests/ProtocolsList/DeleteProtocolsListOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceProtocolsListApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceProtocolsListApi.cs` |
| `DeleteProtocolsListError` | `src/AmazonFirewallManager/Errors/DeleteProtocolsListError.cs` |

### GetProtocolsList

- **Auth**: `options.Sigv4`
- **Signature**: `GetProtocolsList(GetProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetProtocolsListError>> GetProtocolsListAsResult(GetProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProtocolsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProtocolsListOperationRequest` | `src/AmazonFirewallManager/Requests/ProtocolsList/GetProtocolsListOperationRequest.cs` |
| `XAmzTargetGetProtocolsList` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetProtocolsList.cs` |
| `GetProtocolsListError` | `src/AmazonFirewallManager/Errors/GetProtocolsListError.cs` |

### ListProtocolsLists

- **Auth**: `options.Sigv4`
- **Signature**: `ListProtocolsLists(ListProtocolsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListProtocolsListsError>> ListProtocolsListsAsResult(ListProtocolsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProtocolsListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProtocolsListsOperationRequest` | `src/AmazonFirewallManager/Requests/ProtocolsList/ListProtocolsListsOperationRequest.cs` |
| `XAmzTargetListProtocolsLists` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListProtocolsLists.cs` |
| `ListProtocolsListsError` | `src/AmazonFirewallManager/Errors/ListProtocolsListsError.cs` |

### PutProtocolsList

- **Auth**: `options.Sigv4`
- **Signature**: `PutProtocolsList(PutProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutProtocolsListError>> PutProtocolsListAsResult(PutProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutProtocolsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutProtocolsListOperationRequest` | `src/AmazonFirewallManager/Requests/ProtocolsList/PutProtocolsListOperationRequest.cs` |
| `XAmzTargetPutProtocolsList` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutProtocolsList.cs` |
| `PutProtocolsListError` | `src/AmazonFirewallManager/Errors/PutProtocolsListError.cs` |

