<!-- Generated file — do not edit; regenerated with the SDK. -->

# MemberAccounts — operations

Accessor: `client.MemberAccounts` · Source: `src/AmazonFirewallManager/Api/MemberAccounts.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListMemberAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListMemberAccounts(ListMemberAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListMemberAccountsError>> ListMemberAccountsAsResult(ListMemberAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMemberAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMemberAccountsOperationRequest` | `src/AmazonFirewallManager/Requests/MemberAccounts/ListMemberAccountsOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceMemberAccountsApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceMemberAccountsApi.cs` |
| `ListMemberAccountsError` | `src/AmazonFirewallManager/Errors/ListMemberAccountsError.cs` |

