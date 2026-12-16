<!-- Generated file — do not edit; regenerated with the SDK. -->

# AppsList — operations

Accessor: `client.AppsList` · Source: `src/AmazonFirewallManager/Api/AppsList.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAppsList

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAppsList(DeleteAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAppsListError>> DeleteAppsListAsResult(DeleteAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAppsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAppsListOperationRequest` | `src/AmazonFirewallManager/Requests/AppsList/DeleteAppsListOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceAppsListApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceAppsListApi.cs` |
| `DeleteAppsListError` | `src/AmazonFirewallManager/Errors/DeleteAppsListError.cs` |

### GetAppsList

- **Auth**: `options.Sigv4`
- **Signature**: `GetAppsList(GetAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAppsListError>> GetAppsListAsResult(GetAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAppsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAppsListOperationRequest` | `src/AmazonFirewallManager/Requests/AppsList/GetAppsListOperationRequest.cs` |
| `XAmzTargetGetAppsList` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetAppsList.cs` |
| `GetAppsListError` | `src/AmazonFirewallManager/Errors/GetAppsListError.cs` |

### ListAppsLists

- **Auth**: `options.Sigv4`
- **Signature**: `ListAppsLists(ListAppsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAppsListsError>> ListAppsListsAsResult(ListAppsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAppsListsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAppsListsOperationRequest` | `src/AmazonFirewallManager/Requests/AppsList/ListAppsListsOperationRequest.cs` |
| `XAmzTargetListAppsLists` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListAppsLists.cs` |
| `ListAppsListsError` | `src/AmazonFirewallManager/Errors/ListAppsListsError.cs` |

### PutAppsList

- **Auth**: `options.Sigv4`
- **Signature**: `PutAppsList(PutAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAppsListError>> PutAppsListAsResult(PutAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAppsListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAppsListOperationRequest` | `src/AmazonFirewallManager/Requests/AppsList/PutAppsListOperationRequest.cs` |
| `XAmzTargetPutAppsList` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutAppsList.cs` |
| `PutAppsListError` | `src/AmazonFirewallManager/Errors/PutAppsListError.cs` |

