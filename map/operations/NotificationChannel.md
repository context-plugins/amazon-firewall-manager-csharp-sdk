<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotificationChannel — operations

Accessor: `client.NotificationChannel` · Source: `src/AmazonFirewallManager/Api/NotificationChannel.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteNotificationChannel(DeleteNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteNotificationChannelError>> DeleteNotificationChannelAsResult(DeleteNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteNotificationChannelRequest` | `src/AmazonFirewallManager/Requests/NotificationChannel/DeleteNotificationChannelRequest.cs` |
| `XAmzTargetFirewallManagementServiceNotificationChannelApi` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetFirewallManagementServiceNotificationChannelApi.cs` |
| `DeleteNotificationChannelError` | `src/AmazonFirewallManager/Errors/DeleteNotificationChannelError.cs` |

### GetNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `GetNotificationChannel(GetNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetNotificationChannelError>> GetNotificationChannelAsResult(GetNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNotificationChannelRequest` | `src/AmazonFirewallManager/Requests/NotificationChannel/GetNotificationChannelRequest.cs` |
| `XAmzTargetGetNotificationChannel` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetGetNotificationChannel.cs` |
| `GetNotificationChannelError` | `src/AmazonFirewallManager/Errors/GetNotificationChannelError.cs` |

### PutNotificationChannel

- **Auth**: `options.Sigv4`
- **Signature**: `PutNotificationChannel(PutNotificationChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutNotificationChannelError>> PutNotificationChannelAsResult(PutNotificationChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutNotificationChannelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutNotificationChannelOperationRequest` | `src/AmazonFirewallManager/Requests/NotificationChannel/PutNotificationChannelOperationRequest.cs` |
| `XAmzTargetPutNotificationChannel` | `src/AmazonFirewallManager/Models/Enums/XAmzTargetPutNotificationChannel.cs` |
| `PutNotificationChannelError` | `src/AmazonFirewallManager/Errors/PutNotificationChannelError.cs` |

