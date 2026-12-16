<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonFirewallManager/Api/Operations.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateThirdPartyFirewall

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateThirdPartyFirewall(AssociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateThirdPartyFirewallError>> AssociateThirdPartyFirewallAsResult(AssociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateThirdPartyFirewallError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateThirdPartyFirewallOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/AssociateThirdPartyFirewallOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceOperationsApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceOperationsApi.cs` |
| `AssociateThirdPartyFirewallError` | `src/AmazonFirewallManager/Errors/AssociateThirdPartyFirewallError.cs` |

### DeleteResourceSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourceSet(DeleteResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResourceSetError>> DeleteResourceSetAsResult(DeleteResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourceSetOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/DeleteResourceSetOperationRequest.cs` |
| `XAmzTargetDeleteResourceSet` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetDeleteResourceSet.cs` |
| `DeleteResourceSetError` | `src/AmazonFirewallManager/Errors/DeleteResourceSetError.cs` |

### DisassociateThirdPartyFirewall

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateThirdPartyFirewall(DisassociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateThirdPartyFirewallError>> DisassociateThirdPartyFirewallAsResult(DisassociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateThirdPartyFirewallError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateThirdPartyFirewallOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/DisassociateThirdPartyFirewallOperationRequest.cs` |
| `XAmzTargetDisassociateThirdPartyFirewall` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetDisassociateThirdPartyFirewall.cs` |
| `DisassociateThirdPartyFirewallError` | `src/AmazonFirewallManager/Errors/DisassociateThirdPartyFirewallError.cs` |

### GetAdminScope

- **Auth**: `options.Sigv4`
- **Signature**: `GetAdminScope(GetAdminScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAdminScopeError>> GetAdminScopeAsResult(GetAdminScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAdminScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAdminScopeOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/GetAdminScopeOperationRequest.cs` |
| `XAmzTargetGetAdminScope` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetAdminScope.cs` |
| `GetAdminScopeError` | `src/AmazonFirewallManager/Errors/GetAdminScopeError.cs` |

### GetProtectionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetProtectionStatus(GetProtectionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetProtectionStatusError>> GetProtectionStatusAsResult(GetProtectionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProtectionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProtectionStatusOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/GetProtectionStatusOperationRequest.cs` |
| `XAmzTargetGetProtectionStatus` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetProtectionStatus.cs` |
| `GetProtectionStatusError` | `src/AmazonFirewallManager/Errors/GetProtectionStatusError.cs` |

### GetResourceSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceSet(GetResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetResourceSetError>> GetResourceSetAsResult(GetResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceSetOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/GetResourceSetOperationRequest.cs` |
| `XAmzTargetGetResourceSet` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetResourceSet.cs` |
| `GetResourceSetError` | `src/AmazonFirewallManager/Errors/GetResourceSetError.cs` |

### GetThirdPartyFirewallAssociationStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetThirdPartyFirewallAssociationStatus(GetThirdPartyFirewallAssociationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetThirdPartyFirewallAssociationStatusError>> GetThirdPartyFirewallAssociationStatusAsResult(GetThirdPartyFirewallAssociationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThirdPartyFirewallAssociationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThirdPartyFirewallAssociationStatusOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/GetThirdPartyFirewallAssociationStatusOperationRequest.cs` |
| `XAmzTargetGetThirdPartyFirewallAssociationStatus` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetThirdPartyFirewallAssociationStatus.cs` |
| `GetThirdPartyFirewallAssociationStatusError` | `src/AmazonFirewallManager/Errors/GetThirdPartyFirewallAssociationStatusError.cs` |

### GetViolationDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetViolationDetails(GetViolationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetViolationDetailsError>> GetViolationDetailsAsResult(GetViolationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetViolationDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetViolationDetailsOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/GetViolationDetailsOperationRequest.cs` |
| `XAmzTargetGetViolationDetails` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetViolationDetails.cs` |
| `GetViolationDetailsError` | `src/AmazonFirewallManager/Errors/GetViolationDetailsError.cs` |

### ListAdminsManagingAccount

- **Auth**: `options.Sigv4`
- **Signature**: `ListAdminsManagingAccount(ListAdminsManagingAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAdminsManagingAccountError>> ListAdminsManagingAccountAsResult(ListAdminsManagingAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAdminsManagingAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAdminsManagingAccountOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/ListAdminsManagingAccountOperationRequest.cs` |
| `XAmzTargetListAdminsManagingAccount` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListAdminsManagingAccount.cs` |
| `ListAdminsManagingAccountError` | `src/AmazonFirewallManager/Errors/ListAdminsManagingAccountError.cs` |

### ListComplianceStatus

- **Auth**: `options.Sigv4`
- **Signature**: `ListComplianceStatus(ListComplianceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListComplianceStatusError>> ListComplianceStatusAsResult(ListComplianceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComplianceStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComplianceStatusOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/ListComplianceStatusOperationRequest.cs` |
| `XAmzTargetListComplianceStatus` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListComplianceStatus.cs` |
| `ListComplianceStatusError` | `src/AmazonFirewallManager/Errors/ListComplianceStatusError.cs` |

### ListDiscoveredResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListDiscoveredResources(ListDiscoveredResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDiscoveredResourcesError>> ListDiscoveredResourcesAsResult(ListDiscoveredResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDiscoveredResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDiscoveredResourcesOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/ListDiscoveredResourcesOperationRequest.cs` |
| `XAmzTargetListDiscoveredResources` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListDiscoveredResources.cs` |
| `ListDiscoveredResourcesError` | `src/AmazonFirewallManager/Errors/ListDiscoveredResourcesError.cs` |

### ListResourceSetResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceSetResources(ListResourceSetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListResourceSetResourcesError>> ListResourceSetResourcesAsResult(ListResourceSetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListResourceSetResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceSetResourcesOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/ListResourceSetResourcesOperationRequest.cs` |
| `XAmzTargetListResourceSetResources` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListResourceSetResources.cs` |
| `ListResourceSetResourcesError` | `src/AmazonFirewallManager/Errors/ListResourceSetResourcesError.cs` |

### ListThirdPartyFirewallFirewallPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `ListThirdPartyFirewallFirewallPolicies(ListThirdPartyFirewallFirewallPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListThirdPartyFirewallFirewallPoliciesError>> ListThirdPartyFirewallFirewallPoliciesAsResult(ListThirdPartyFirewallFirewallPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListThirdPartyFirewallFirewallPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListThirdPartyFirewallFirewallPoliciesOperationRequest` | `src/AmazonFirewallManager/Requests/Operations/ListThirdPartyFirewallFirewallPoliciesOperationRequest.cs` |
| `XAmzTargetListThirdPartyFirewallFirewallPolicies` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetListThirdPartyFirewallFirewallPolicies.cs` |
| `ListThirdPartyFirewallFirewallPoliciesError` | `src/AmazonFirewallManager/Errors/ListThirdPartyFirewallFirewallPoliciesError.cs` |

