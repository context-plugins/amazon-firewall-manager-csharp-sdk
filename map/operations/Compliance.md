<!-- Generated file — do not edit; regenerated with the SDK. -->

# Compliance — operations

Accessor: `client.Compliance` · Source: `src/AmazonFirewallManager/Api/Compliance.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetComplianceDetail

- **Auth**: `options.Sigv4`
- **Signature**: `GetComplianceDetail(GetComplianceDetailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetComplianceDetailError>> GetComplianceDetailAsResult(GetComplianceDetailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetComplianceDetailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetComplianceDetailOperationRequest` | `src/AmazonFirewallManager/Requests/Compliance/GetComplianceDetailOperationRequest.cs` |
| `XAmzTargetFirewallManagementServiceComplianceApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceComplianceApi.cs` |
| `GetComplianceDetailError` | `src/AmazonFirewallManager/Errors/GetComplianceDetailError.cs` |

