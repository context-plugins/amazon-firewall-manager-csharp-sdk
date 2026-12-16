<!-- Generated file — do not edit; regenerated with the SDK. -->

# AdminAccounts — operations

Accessor: `client.AdminAccounts` · Source: `src/AmazonFirewallManager/Api/AdminAccounts.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAdminAccount(AssociateAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateAdminAccountError>> AssociateAdminAccountAsResult(AssociateAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAdminAccountOperationRequest` | `src/AmazonFirewallManager/Requests/AdminAccounts/AssociateAdminAccountOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonFirewallManager/Models/Enums/XAmzTarget.cs` |
| `AssociateAdminAccountError` | `src/AmazonFirewallManager/Errors/AssociateAdminAccountError.cs` |

### DisassociateAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAdminAccount(DisassociateAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateAdminAccountError>> DisassociateAdminAccountAsResult(DisassociateAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAdminAccountRequest` | `src/AmazonFirewallManager/Requests/AdminAccounts/DisassociateAdminAccountRequest.cs` |
| `XAmzTargetDisassociateAdminAccount` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetDisassociateAdminAccount.cs` |
| `DisassociateAdminAccountError` | `src/AmazonFirewallManager/Errors/DisassociateAdminAccountError.cs` |

### GetAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetAdminAccount(GetAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAdminAccountError>> GetAdminAccountAsResult(GetAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdminAccountRequest` | `src/AmazonFirewallManager/Requests/AdminAccounts/GetAdminAccountRequest.cs` |
| `XAmzTargetGetAdminAccount` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetAdminAccount.cs` |
| `GetAdminAccountError` | `src/AmazonFirewallManager/Errors/GetAdminAccountError.cs` |

### ListAdminAccountsForOrganization

- **Auth**: `options.Sigv4`
- **Signature**: `ListAdminAccountsForOrganization(ListAdminAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAdminAccountsForOrganizationError>> ListAdminAccountsForOrganizationAsResult(ListAdminAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAdminAccountsForOrganizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdminAccountsForOrganizationOperationRequest` | `src/AmazonFirewallManager/Requests/AdminAccounts/ListAdminAccountsForOrganizationOperationRequest.cs` |
| `XAmzTargetListAdminAccountsForOrganization` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListAdminAccountsForOrganization.cs` |
| `ListAdminAccountsForOrganizationError` | `src/AmazonFirewallManager/Errors/ListAdminAccountsForOrganizationError.cs` |

### PutAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `PutAdminAccount(PutAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAdminAccountError>> PutAdminAccountAsResult(PutAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAdminAccountOperationRequest` | `src/AmazonFirewallManager/Requests/AdminAccounts/PutAdminAccountOperationRequest.cs` |
| `XAmzTargetPutAdminAccount` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutAdminAccount.cs` |
| `PutAdminAccountError` | `src/AmazonFirewallManager/Errors/PutAdminAccountError.cs` |

