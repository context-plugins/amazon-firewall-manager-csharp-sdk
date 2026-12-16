<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policies — operations

Accessor: `client.Policies` · Source: `src/AmazonFirewallManager/Api/Policies.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeletePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePolicy(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePolicyError>> DeletePolicyAsResult(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePolicyOperationRequest` | `src/AmazonFirewallManager/Requests/Policies/DeletePolicyOperationRequest.cs` |
| `XAmzTargetFirewallManagementServicePoliciesApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServicePoliciesApi.cs` |
| `DeletePolicyError` | `src/AmazonFirewallManager/Errors/DeletePolicyError.cs` |

### GetPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetPolicy(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPolicyError>> GetPolicyAsResult(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolicyOperationRequest` | `src/AmazonFirewallManager/Requests/Policies/GetPolicyOperationRequest.cs` |
| `XAmzTargetGetPolicy` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetPolicy.cs` |
| `GetPolicyError` | `src/AmazonFirewallManager/Errors/GetPolicyError.cs` |

### ListPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListPolicies(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPoliciesError>> ListPoliciesAsResult(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPoliciesOperationRequest` | `src/AmazonFirewallManager/Requests/Policies/ListPoliciesOperationRequest.cs` |
| `XAmzTargetListPolicies` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListPolicies.cs` |
| `ListPoliciesError` | `src/AmazonFirewallManager/Errors/ListPoliciesError.cs` |

### PutPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutPolicy(PutPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutPolicyError>> PutPolicyAsResult(PutPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPolicyOperationRequest` | `src/AmazonFirewallManager/Requests/Policies/PutPolicyOperationRequest.cs` |
| `XAmzTargetPutPolicy` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutPolicy.cs` |
| `PutPolicyError` | `src/AmazonFirewallManager/Errors/PutPolicyError.cs` |

