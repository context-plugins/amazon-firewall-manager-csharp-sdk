# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonFirewallManagerClient](src/AmazonFirewallManager/AmazonFirewallManagerClient.cs)

## AdminAccounts

> Source: [AdminAccounts](src/AmazonFirewallManager/Api/AdminAccounts.cs)

<details>
<summary><code>Task AssociateAdminAccount(AssociateAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets a Firewall Manager default administrator account. The Firewall Manager default administrator account can manage third-party firewalls and has full administrative scope that allows administration of all policy types, accounts, organizational units, and Regions. This account must be a member account of the organization in Organizations whose resources you want to protect. For information about working with Firewall Manager administrator accounts, see Managing Firewall Manager administrators in the Firewall Manager Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdminAccounts.AssociateAdminAccount(new AssociateAdminAccountOperationRequest
    {
        XAmzTarget = XAmzTarget.Awsfms20180101AssociateAdminAccount,
    });
}
catch (ApiException<AssociateAdminAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdminAccounts.AssociateAdminAccountAsResult(new AssociateAdminAccountOperationRequest
{
    XAmzTarget = XAmzTarget.Awsfms20180101AssociateAdminAccount,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateAdminAccountOperationRequest](src/AmazonFirewallManager/Requests/AdminAccounts/AssociateAdminAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[AssociateAdminAccountError](src/AmazonFirewallManager/Errors/AssociateAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateAdminAccountError&gt;&gt; AssociateAdminAccountAsResult(AssociateAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateAdminAccount(DisassociateAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an Firewall Manager administrator account. To set a different account as an Firewall Manager administrator, submit a PutAdminAccount request. To set an account as a default administrator account, you must submit an AssociateAdminAccount request. Disassociation of the default administrator account follows the first in, last out principle. If you are the default administrator, all Firewall Manager administrators within the organization must first disassociate their accounts before you can disassociate your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdminAccounts.DisassociateAdminAccount(new DisassociateAdminAccountRequest
    {
        XAmzTarget = XAmzTargetDisassociateAdminAccount.Awsfms20180101DisassociateAdminAccount,
    });
}
catch (ApiException<DisassociateAdminAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdminAccounts.DisassociateAdminAccountAsResult(new DisassociateAdminAccountRequest
{
    XAmzTarget = XAmzTargetDisassociateAdminAccount.Awsfms20180101DisassociateAdminAccount,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateAdminAccountRequest](src/AmazonFirewallManager/Requests/AdminAccounts/DisassociateAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DisassociateAdminAccountError](src/AmazonFirewallManager/Errors/DisassociateAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateAdminAccountError&gt;&gt; DisassociateAdminAccountAsResult(DisassociateAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAdminAccount(GetAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Organizations account that is associated with Firewall Manager as the Firewall Manager default administrator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdminAccounts.GetAdminAccount(new GetAdminAccountRequest
    {
        XAmzTarget = XAmzTargetGetAdminAccount.Awsfms20180101GetAdminAccount,
    });
}
catch (ApiException<GetAdminAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdminAccounts.GetAdminAccountAsResult(new GetAdminAccountRequest
{
    XAmzTarget = XAmzTargetGetAdminAccount.Awsfms20180101GetAdminAccount,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdminAccountRequest](src/AmazonFirewallManager/Requests/AdminAccounts/GetAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetAdminAccountError](src/AmazonFirewallManager/Errors/GetAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAdminAccountError&gt;&gt; GetAdminAccountAsResult(GetAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAdminAccountsForOrganization(ListAdminAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a AdminAccounts object that lists the Firewall Manager administrators within the organization that are onboarded to Firewall Manager by AssociateAdminAccount. This operation can be called only from the organization's management account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdminAccounts.ListAdminAccountsForOrganization(new ListAdminAccountsForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetListAdminAccountsForOrganization.Awsfms20180101ListAdminAccountsForOrganization,
    });
}
catch (ApiException<ListAdminAccountsForOrganizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdminAccounts.ListAdminAccountsForOrganizationAsResult(
    new ListAdminAccountsForOrganizationOperationRequest
    {
        XAmzTarget = XAmzTargetListAdminAccountsForOrganization.Awsfms20180101ListAdminAccountsForOrganization,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdminAccountsForOrganizationOperationRequest](src/AmazonFirewallManager/Requests/AdminAccounts/ListAdminAccountsForOrganizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListAdminAccountsForOrganizationError](src/AmazonFirewallManager/Errors/ListAdminAccountsForOrganizationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAdminAccountsForOrganizationError&gt;&gt; ListAdminAccountsForOrganizationAsResult(ListAdminAccountsForOrganizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAdminAccount(PutAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an Firewall Manager administrator account. The account must be a member of the organization that was onboarded to Firewall Manager by AssociateAdminAccount. Only the organization's management account can create an Firewall Manager administrator account. When you create an Firewall Manager administrator account, the service checks to see if the account is already a delegated administrator within Organizations. If the account isn't a delegated administrator, Firewall Manager calls Organizations to delegate the account within Organizations. For more information about administrator accounts within Organizations, see Managing the Amazon Web Services Accounts in Your Organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AdminAccounts.PutAdminAccount(new PutAdminAccountOperationRequest
    {
        XAmzTarget = XAmzTargetPutAdminAccount.Awsfms20180101PutAdminAccount,
    });
}
catch (ApiException<PutAdminAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AdminAccounts.PutAdminAccountAsResult(new PutAdminAccountOperationRequest
{
    XAmzTarget = XAmzTargetPutAdminAccount.Awsfms20180101PutAdminAccount,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAdminAccountOperationRequest](src/AmazonFirewallManager/Requests/AdminAccounts/PutAdminAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutAdminAccountError](src/AmazonFirewallManager/Errors/PutAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAdminAccountError&gt;&gt; PutAdminAccountAsResult(PutAdminAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AppsList

> Source: [AppsList](src/AmazonFirewallManager/Api/AppsList.cs)

<details>
<summary><code>Task DeleteAppsList(DeleteAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes an Firewall Manager applications list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppsList.DeleteAppsList(new DeleteAppsListOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceAppsListApi.Awsfms20180101DeleteAppsList,
    });
}
catch (ApiException<DeleteAppsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppsList.DeleteAppsListAsResult(new DeleteAppsListOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceAppsListApi.Awsfms20180101DeleteAppsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAppsListOperationRequest](src/AmazonFirewallManager/Requests/AppsList/DeleteAppsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DeleteAppsListError](src/AmazonFirewallManager/Errors/DeleteAppsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteAppsListError&gt;&gt; DeleteAppsListAsResult(DeleteAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAppsList(GetAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified Firewall Manager applications list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppsList.GetAppsList(new GetAppsListOperationRequest
    {
        XAmzTarget = XAmzTargetGetAppsList.Awsfms20180101GetAppsList,
    });
}
catch (ApiException<GetAppsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppsList.GetAppsListAsResult(new GetAppsListOperationRequest
{
    XAmzTarget = XAmzTargetGetAppsList.Awsfms20180101GetAppsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAppsListOperationRequest](src/AmazonFirewallManager/Requests/AppsList/GetAppsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetAppsListError](src/AmazonFirewallManager/Errors/GetAppsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAppsListError&gt;&gt; GetAppsListAsResult(GetAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAppsLists(ListAppsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of AppsListDataSummary objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppsList.ListAppsLists(new ListAppsListsOperationRequest
    {
        XAmzTarget = XAmzTargetListAppsLists.Awsfms20180101ListAppsLists,
    });
}
catch (ApiException<ListAppsListsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppsList.ListAppsListsAsResult(new ListAppsListsOperationRequest
{
    XAmzTarget = XAmzTargetListAppsLists.Awsfms20180101ListAppsLists,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAppsListsOperationRequest](src/AmazonFirewallManager/Requests/AppsList/ListAppsListsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListAppsListsError](src/AmazonFirewallManager/Errors/ListAppsListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAppsListsError&gt;&gt; ListAppsListsAsResult(ListAppsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutAppsList(PutAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Firewall Manager applications list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AppsList.PutAppsList(new PutAppsListOperationRequest
    {
        XAmzTarget = XAmzTargetPutAppsList.Awsfms20180101PutAppsList,
    });
}
catch (ApiException<PutAppsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AppsList.PutAppsListAsResult(new PutAppsListOperationRequest
{
    XAmzTarget = XAmzTargetPutAppsList.Awsfms20180101PutAppsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAppsListOperationRequest](src/AmazonFirewallManager/Requests/AppsList/PutAppsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutAppsListError](src/AmazonFirewallManager/Errors/PutAppsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutAppsListError&gt;&gt; PutAppsListAsResult(PutAppsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Compliance

> Source: [Compliance](src/AmazonFirewallManager/Api/Compliance.cs)

<details>
<summary><code>Task GetComplianceDetail(GetComplianceDetailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed compliance information about the specified member account. Details include resources that are in and out of compliance with the specified policy. The reasons for resources being considered compliant depend on the Firewall Manager policy type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Compliance.GetComplianceDetail(new GetComplianceDetailOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceComplianceApi.Awsfms20180101GetComplianceDetail,
    });
}
catch (ApiException<GetComplianceDetailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Compliance.GetComplianceDetailAsResult(new GetComplianceDetailOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceComplianceApi.Awsfms20180101GetComplianceDetail,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetComplianceDetailOperationRequest](src/AmazonFirewallManager/Requests/Compliance/GetComplianceDetailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetComplianceDetailError](src/AmazonFirewallManager/Errors/GetComplianceDetailError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetComplianceDetailError&gt;&gt; GetComplianceDetailAsResult(GetComplianceDetailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MemberAccounts

> Source: [MemberAccounts](src/AmazonFirewallManager/Api/MemberAccounts.cs)

<details>
<summary><code>Task ListMemberAccounts(ListMemberAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a MemberAccounts object that lists the member accounts in the administrator's Amazon Web Services organization. Either an Firewall Manager administrator or the organization's management account can make this request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MemberAccounts.ListMemberAccounts(new ListMemberAccountsOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceMemberAccountsApi.Awsfms20180101ListMemberAccounts,
    });
}
catch (ApiException<ListMemberAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.MemberAccounts.ListMemberAccountsAsResult(new ListMemberAccountsOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceMemberAccountsApi.Awsfms20180101ListMemberAccounts,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListMemberAccountsOperationRequest](src/AmazonFirewallManager/Requests/MemberAccounts/ListMemberAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListMemberAccountsError](src/AmazonFirewallManager/Errors/ListMemberAccountsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListMemberAccountsError&gt;&gt; ListMemberAccountsAsResult(ListMemberAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NotificationChannel

> Source: [NotificationChannel](src/AmazonFirewallManager/Api/NotificationChannel.cs)

<details>
<summary><code>Task DeleteNotificationChannel(DeleteNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an Firewall Manager association with the IAM role and the Amazon Simple Notification Service (SNS) topic that is used to record Firewall Manager SNS logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationChannel.DeleteNotificationChannel(new DeleteNotificationChannelRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceNotificationChannelApi.Awsfms20180101DeleteNotificationChannel,
    });
}
catch (ApiException<DeleteNotificationChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationChannel.DeleteNotificationChannelAsResult(new DeleteNotificationChannelRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceNotificationChannelApi.Awsfms20180101DeleteNotificationChannel,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteNotificationChannelRequest](src/AmazonFirewallManager/Requests/NotificationChannel/DeleteNotificationChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DeleteNotificationChannelError](src/AmazonFirewallManager/Errors/DeleteNotificationChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteNotificationChannelError&gt;&gt; DeleteNotificationChannelAsResult(DeleteNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetNotificationChannel(GetNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Information about the Amazon Simple Notification Service (SNS) topic that is used to record Firewall Manager SNS logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationChannel.GetNotificationChannel(new GetNotificationChannelRequest
    {
        XAmzTarget = XAmzTargetGetNotificationChannel.Awsfms20180101GetNotificationChannel,
    });
}
catch (ApiException<GetNotificationChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationChannel.GetNotificationChannelAsResult(new GetNotificationChannelRequest
{
    XAmzTarget = XAmzTargetGetNotificationChannel.Awsfms20180101GetNotificationChannel,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNotificationChannelRequest](src/AmazonFirewallManager/Requests/NotificationChannel/GetNotificationChannelRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetNotificationChannelError](src/AmazonFirewallManager/Errors/GetNotificationChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetNotificationChannelError&gt;&gt; GetNotificationChannelAsResult(GetNotificationChannelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutNotificationChannel(PutNotificationChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Designates the IAM role and Amazon Simple Notification Service (SNS) topic that Firewall Manager uses to record SNS logs. To perform this action outside of the console, you must first configure the SNS topic's access policy to allow the SnsRoleName to publish SNS logs. If the SnsRoleName provided is a role other than the AWSServiceRoleForFMS service-linked role, this role must have a trust relationship configured to allow the Firewall Manager service principal fms.amazonaws.com to assume this role. For information about configuring an SNS access policy, see Service roles for Firewall Manager in the Firewall Manager Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.NotificationChannel.PutNotificationChannel(new PutNotificationChannelOperationRequest
    {
        XAmzTarget = XAmzTargetPutNotificationChannel.Awsfms20180101PutNotificationChannel,
    });
}
catch (ApiException<PutNotificationChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.NotificationChannel.PutNotificationChannelAsResult(new PutNotificationChannelOperationRequest
{
    XAmzTarget = XAmzTargetPutNotificationChannel.Awsfms20180101PutNotificationChannel,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutNotificationChannelOperationRequest](src/AmazonFirewallManager/Requests/NotificationChannel/PutNotificationChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutNotificationChannelError](src/AmazonFirewallManager/Errors/PutNotificationChannelError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutNotificationChannelError&gt;&gt; PutNotificationChannelAsResult(PutNotificationChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonFirewallManager/Api/Operations.cs)

<details>
<summary><code>Task AssociateThirdPartyFirewall(AssociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the Firewall Manager policy administrator as a tenant administrator of a third-party firewall service. A tenant is an instance of the third-party firewall service that's associated with your Amazon Web Services customer account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AssociateThirdPartyFirewall(new AssociateThirdPartyFirewallOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceOperationsApi.Awsfms20180101AssociateThirdPartyFirewall,
    });
}
catch (ApiException<AssociateThirdPartyFirewallError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AssociateThirdPartyFirewallAsResult(new AssociateThirdPartyFirewallOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceOperationsApi.Awsfms20180101AssociateThirdPartyFirewall,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateThirdPartyFirewallOperationRequest](src/AmazonFirewallManager/Requests/Operations/AssociateThirdPartyFirewallOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[AssociateThirdPartyFirewallError](src/AmazonFirewallManager/Errors/AssociateThirdPartyFirewallError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AssociateThirdPartyFirewallError&gt;&gt; AssociateThirdPartyFirewallAsResult(AssociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteResourceSet(DeleteResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified ResourceSet.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteResourceSet(new DeleteResourceSetOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteResourceSet.Awsfms20180101DeleteResourceSet,
    });
}
catch (ApiException<DeleteResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteResourceSetAsResult(new DeleteResourceSetOperationRequest
{
    XAmzTarget = XAmzTargetDeleteResourceSet.Awsfms20180101DeleteResourceSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourceSetOperationRequest](src/AmazonFirewallManager/Requests/Operations/DeleteResourceSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DeleteResourceSetError](src/AmazonFirewallManager/Errors/DeleteResourceSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteResourceSetError&gt;&gt; DeleteResourceSetAsResult(DeleteResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateThirdPartyFirewall(DisassociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a Firewall Manager policy administrator from a third-party firewall tenant. When you call DisassociateThirdPartyFirewall, the third-party firewall vendor deletes all of the firewalls that are associated with the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisassociateThirdPartyFirewall(new DisassociateThirdPartyFirewallOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateThirdPartyFirewall.Awsfms20180101DisassociateThirdPartyFirewall,
    });
}
catch (ApiException<DisassociateThirdPartyFirewallError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DisassociateThirdPartyFirewallAsResult(
    new DisassociateThirdPartyFirewallOperationRequest
    {
        XAmzTarget = XAmzTargetDisassociateThirdPartyFirewall.Awsfms20180101DisassociateThirdPartyFirewall,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateThirdPartyFirewallOperationRequest](src/AmazonFirewallManager/Requests/Operations/DisassociateThirdPartyFirewallOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DisassociateThirdPartyFirewallError](src/AmazonFirewallManager/Errors/DisassociateThirdPartyFirewallError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateThirdPartyFirewallError&gt;&gt; DisassociateThirdPartyFirewallAsResult(DisassociateThirdPartyFirewallOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetAdminScope(GetAdminScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified account's administrative scope. The administrative scope defines the resources that an Firewall Manager administrator can manage.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetAdminScope(new GetAdminScopeOperationRequest
    {
        XAmzTarget = XAmzTargetGetAdminScope.Awsfms20180101GetAdminScope,
    });
}
catch (ApiException<GetAdminScopeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetAdminScopeAsResult(new GetAdminScopeOperationRequest
{
    XAmzTarget = XAmzTargetGetAdminScope.Awsfms20180101GetAdminScope,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAdminScopeOperationRequest](src/AmazonFirewallManager/Requests/Operations/GetAdminScopeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetAdminScopeError](src/AmazonFirewallManager/Errors/GetAdminScopeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetAdminScopeError&gt;&gt; GetAdminScopeAsResult(GetAdminScopeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetProtectionStatus(GetProtectionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If you created a Shield Advanced policy, returns policy-level attack summary information in the event of a potential DDoS attack. Other policy types are currently unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetProtectionStatus(new GetProtectionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetProtectionStatus.Awsfms20180101GetProtectionStatus,
    });
}
catch (ApiException<GetProtectionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetProtectionStatusAsResult(new GetProtectionStatusOperationRequest
{
    XAmzTarget = XAmzTargetGetProtectionStatus.Awsfms20180101GetProtectionStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProtectionStatusOperationRequest](src/AmazonFirewallManager/Requests/Operations/GetProtectionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetProtectionStatusError](src/AmazonFirewallManager/Errors/GetProtectionStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetProtectionStatusError&gt;&gt; GetProtectionStatusAsResult(GetProtectionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourceSet(GetResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specific resource set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetResourceSet(new GetResourceSetOperationRequest
    {
        XAmzTarget = XAmzTargetGetResourceSet.Awsfms20180101GetResourceSet,
    });
}
catch (ApiException<GetResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetResourceSetAsResult(new GetResourceSetOperationRequest
{
    XAmzTarget = XAmzTargetGetResourceSet.Awsfms20180101GetResourceSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourceSetOperationRequest](src/AmazonFirewallManager/Requests/Operations/GetResourceSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetResourceSetError](src/AmazonFirewallManager/Errors/GetResourceSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetResourceSetError&gt;&gt; GetResourceSetAsResult(GetResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetThirdPartyFirewallAssociationStatus(GetThirdPartyFirewallAssociationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The onboarding status of a Firewall Manager admin account to third-party firewall vendor tenant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetThirdPartyFirewallAssociationStatus(
        new GetThirdPartyFirewallAssociationStatusOperationRequest
        {
            XAmzTarget = XAmzTargetGetThirdPartyFirewallAssociationStatus.Awsfms20180101GetThirdPartyFirewallAssociationStatus,
        });
}
catch (ApiException<GetThirdPartyFirewallAssociationStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetThirdPartyFirewallAssociationStatusAsResult(
    new GetThirdPartyFirewallAssociationStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetThirdPartyFirewallAssociationStatus.Awsfms20180101GetThirdPartyFirewallAssociationStatus,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThirdPartyFirewallAssociationStatusOperationRequest](src/AmazonFirewallManager/Requests/Operations/GetThirdPartyFirewallAssociationStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetThirdPartyFirewallAssociationStatusError](src/AmazonFirewallManager/Errors/GetThirdPartyFirewallAssociationStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetThirdPartyFirewallAssociationStatusError&gt;&gt; GetThirdPartyFirewallAssociationStatusAsResult(GetThirdPartyFirewallAssociationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetViolationDetails(GetViolationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves violations for a resource based on the specified Firewall Manager policy and Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetViolationDetails(new GetViolationDetailsOperationRequest
    {
        XAmzTarget = XAmzTargetGetViolationDetails.Awsfms20180101GetViolationDetails,
    });
}
catch (ApiException<GetViolationDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetViolationDetailsAsResult(new GetViolationDetailsOperationRequest
{
    XAmzTarget = XAmzTargetGetViolationDetails.Awsfms20180101GetViolationDetails,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetViolationDetailsOperationRequest](src/AmazonFirewallManager/Requests/Operations/GetViolationDetailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetViolationDetailsError](src/AmazonFirewallManager/Errors/GetViolationDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetViolationDetailsError&gt;&gt; GetViolationDetailsAsResult(GetViolationDetailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAdminsManagingAccount(ListAdminsManagingAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the accounts that are managing the specified Organizations member account. This is useful for any member account so that they can view the accounts who are managing their account. This operation only returns the managing administrators that have the requested account within their AdminScope.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAdminsManagingAccount(new ListAdminsManagingAccountOperationRequest
    {
        XAmzTarget = XAmzTargetListAdminsManagingAccount.Awsfms20180101ListAdminsManagingAccount,
    });
}
catch (ApiException<ListAdminsManagingAccountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAdminsManagingAccountAsResult(new ListAdminsManagingAccountOperationRequest
{
    XAmzTarget = XAmzTargetListAdminsManagingAccount.Awsfms20180101ListAdminsManagingAccount,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAdminsManagingAccountOperationRequest](src/AmazonFirewallManager/Requests/Operations/ListAdminsManagingAccountOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListAdminsManagingAccountError](src/AmazonFirewallManager/Errors/ListAdminsManagingAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAdminsManagingAccountError&gt;&gt; ListAdminsManagingAccountAsResult(ListAdminsManagingAccountOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListComplianceStatus(ListComplianceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of PolicyComplianceStatus objects. Use PolicyComplianceStatus to get a summary of which member accounts are protected by the specified policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListComplianceStatus(new ListComplianceStatusOperationRequest
    {
        XAmzTarget = XAmzTargetListComplianceStatus.Awsfms20180101ListComplianceStatus,
    });
}
catch (ApiException<ListComplianceStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListComplianceStatusAsResult(new ListComplianceStatusOperationRequest
{
    XAmzTarget = XAmzTargetListComplianceStatus.Awsfms20180101ListComplianceStatus,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListComplianceStatusOperationRequest](src/AmazonFirewallManager/Requests/Operations/ListComplianceStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListComplianceStatusError](src/AmazonFirewallManager/Errors/ListComplianceStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListComplianceStatusError&gt;&gt; ListComplianceStatusAsResult(ListComplianceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDiscoveredResources(ListDiscoveredResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of resources in the organization's accounts that are available to be associated with a resource set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListDiscoveredResources(new ListDiscoveredResourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListDiscoveredResources.Awsfms20180101ListDiscoveredResources,
    });
}
catch (ApiException<ListDiscoveredResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListDiscoveredResourcesAsResult(new ListDiscoveredResourcesOperationRequest
{
    XAmzTarget = XAmzTargetListDiscoveredResources.Awsfms20180101ListDiscoveredResources,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDiscoveredResourcesOperationRequest](src/AmazonFirewallManager/Requests/Operations/ListDiscoveredResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListDiscoveredResourcesError](src/AmazonFirewallManager/Errors/ListDiscoveredResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDiscoveredResourcesError&gt;&gt; ListDiscoveredResourcesAsResult(ListDiscoveredResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceSetResources(ListResourceSetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of resources that are currently associated to a resource set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListResourceSetResources(new ListResourceSetResourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListResourceSetResources.Awsfms20180101ListResourceSetResources,
    });
}
catch (ApiException<ListResourceSetResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListResourceSetResourcesAsResult(new ListResourceSetResourcesOperationRequest
{
    XAmzTarget = XAmzTargetListResourceSetResources.Awsfms20180101ListResourceSetResources,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceSetResourcesOperationRequest](src/AmazonFirewallManager/Requests/Operations/ListResourceSetResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListResourceSetResourcesError](src/AmazonFirewallManager/Errors/ListResourceSetResourcesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListResourceSetResourcesError&gt;&gt; ListResourceSetResourcesAsResult(ListResourceSetResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListThirdPartyFirewallFirewallPolicies(ListThirdPartyFirewallFirewallPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of all of the third-party firewall policies that are associated with the third-party firewall administrator's account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListThirdPartyFirewallFirewallPolicies(
        new ListThirdPartyFirewallFirewallPoliciesOperationRequest
        {
            XAmzTarget = XAmzTargetListThirdPartyFirewallFirewallPolicies.Awsfms20180101ListThirdPartyFirewallFirewallPolicies,
        });
}
catch (ApiException<ListThirdPartyFirewallFirewallPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListThirdPartyFirewallFirewallPoliciesAsResult(
    new ListThirdPartyFirewallFirewallPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetListThirdPartyFirewallFirewallPolicies.Awsfms20180101ListThirdPartyFirewallFirewallPolicies,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListThirdPartyFirewallFirewallPoliciesOperationRequest](src/AmazonFirewallManager/Requests/Operations/ListThirdPartyFirewallFirewallPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListThirdPartyFirewallFirewallPoliciesError](src/AmazonFirewallManager/Errors/ListThirdPartyFirewallFirewallPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListThirdPartyFirewallFirewallPoliciesError&gt;&gt; ListThirdPartyFirewallFirewallPoliciesAsResult(ListThirdPartyFirewallFirewallPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Policies

> Source: [Policies](src/AmazonFirewallManager/Api/Policies.cs)

<details>
<summary><code>Task DeletePolicy(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes an Firewall Manager policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.DeletePolicy(new DeletePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServicePoliciesApi.Awsfms20180101DeletePolicy,
    });
}
catch (ApiException<DeletePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.DeletePolicyAsResult(new DeletePolicyOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServicePoliciesApi.Awsfms20180101DeletePolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePolicyOperationRequest](src/AmazonFirewallManager/Requests/Policies/DeletePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DeletePolicyError](src/AmazonFirewallManager/Errors/DeletePolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePolicyError&gt;&gt; DeletePolicyAsResult(DeletePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPolicy(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified Firewall Manager policy.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.GetPolicy(new GetPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetPolicy.Awsfms20180101GetPolicy,
    });
}
catch (ApiException<GetPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.GetPolicyAsResult(new GetPolicyOperationRequest
{
    XAmzTarget = XAmzTargetGetPolicy.Awsfms20180101GetPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolicyOperationRequest](src/AmazonFirewallManager/Requests/Policies/GetPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetPolicyError](src/AmazonFirewallManager/Errors/GetPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPolicyError&gt;&gt; GetPolicyAsResult(GetPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPolicies(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of PolicySummary objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.ListPolicies(new ListPoliciesOperationRequest
    {
        XAmzTarget = XAmzTargetListPolicies.Awsfms20180101ListPolicies,
    });
}
catch (ApiException<ListPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.ListPoliciesAsResult(new ListPoliciesOperationRequest
{
    XAmzTarget = XAmzTargetListPolicies.Awsfms20180101ListPolicies,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPoliciesOperationRequest](src/AmazonFirewallManager/Requests/Policies/ListPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListPoliciesError](src/AmazonFirewallManager/Errors/ListPoliciesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPoliciesError&gt;&gt; ListPoliciesAsResult(ListPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPolicy(PutPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Firewall Manager policy. A Firewall Manager policy is specific to the individual policy type. If you want to enforce multiple policy types across accounts, you can create multiple policies. You can create more than one policy for each type. If you add a new account to an organization that you created with Organizations, Firewall Manager automatically applies the policy to the resources in that account that are within scope of the policy. Firewall Manager provides the following types of policies: WAF policy - This policy applies WAF web ACL protections to specified accounts and resources. Shield Advanced policy - This policy applies Shield Advanced protection to specified accounts and resources. Security Groups policy - This type of policy gives you control over security groups that are in use throughout your organization in Organizations and lets you enforce a baseline set of rules across your organization. Network ACL policy - This type of policy gives you control over the network ACLs that are in use throughout your organization in Organizations and lets you enforce a baseline set of first and last network ACL rules across your organization. Network Firewall policy - T

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Policies.PutPolicy(new PutPolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutPolicy.Awsfms20180101PutPolicy,
    });
}
catch (ApiException<PutPolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Policies.PutPolicyAsResult(new PutPolicyOperationRequest
{
    XAmzTarget = XAmzTargetPutPolicy.Awsfms20180101PutPolicy,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPolicyOperationRequest](src/AmazonFirewallManager/Requests/Policies/PutPolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutPolicyError](src/AmazonFirewallManager/Errors/PutPolicyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutPolicyError&gt;&gt; PutPolicyAsResult(PutPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ProtocolsList

> Source: [ProtocolsList](src/AmazonFirewallManager/Api/ProtocolsList.cs)

<details>
<summary><code>Task DeleteProtocolsList(DeleteProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes an Firewall Manager protocols list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProtocolsList.DeleteProtocolsList(new DeleteProtocolsListOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceProtocolsListApi.Awsfms20180101DeleteProtocolsList,
    });
}
catch (ApiException<DeleteProtocolsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProtocolsList.DeleteProtocolsListAsResult(new DeleteProtocolsListOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceProtocolsListApi.Awsfms20180101DeleteProtocolsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProtocolsListOperationRequest](src/AmazonFirewallManager/Requests/ProtocolsList/DeleteProtocolsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[DeleteProtocolsListError](src/AmazonFirewallManager/Errors/DeleteProtocolsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteProtocolsListError&gt;&gt; DeleteProtocolsListAsResult(DeleteProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetProtocolsList(GetProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the specified Firewall Manager protocols list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProtocolsList.GetProtocolsList(new GetProtocolsListOperationRequest
    {
        XAmzTarget = XAmzTargetGetProtocolsList.Awsfms20180101GetProtocolsList,
    });
}
catch (ApiException<GetProtocolsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProtocolsList.GetProtocolsListAsResult(new GetProtocolsListOperationRequest
{
    XAmzTarget = XAmzTargetGetProtocolsList.Awsfms20180101GetProtocolsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProtocolsListOperationRequest](src/AmazonFirewallManager/Requests/ProtocolsList/GetProtocolsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[GetProtocolsListError](src/AmazonFirewallManager/Errors/GetProtocolsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetProtocolsListError&gt;&gt; GetProtocolsListAsResult(GetProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListProtocolsLists(ListProtocolsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of ProtocolsListDataSummary objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProtocolsList.ListProtocolsLists(new ListProtocolsListsOperationRequest
    {
        XAmzTarget = XAmzTargetListProtocolsLists.Awsfms20180101ListProtocolsLists,
    });
}
catch (ApiException<ListProtocolsListsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProtocolsList.ListProtocolsListsAsResult(new ListProtocolsListsOperationRequest
{
    XAmzTarget = XAmzTargetListProtocolsLists.Awsfms20180101ListProtocolsLists,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProtocolsListsOperationRequest](src/AmazonFirewallManager/Requests/ProtocolsList/ListProtocolsListsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListProtocolsListsError](src/AmazonFirewallManager/Errors/ListProtocolsListsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListProtocolsListsError&gt;&gt; ListProtocolsListsAsResult(ListProtocolsListsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutProtocolsList(PutProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an Firewall Manager protocols list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ProtocolsList.PutProtocolsList(new PutProtocolsListOperationRequest
    {
        XAmzTarget = XAmzTargetPutProtocolsList.Awsfms20180101PutProtocolsList,
    });
}
catch (ApiException<PutProtocolsListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ProtocolsList.PutProtocolsListAsResult(new PutProtocolsListOperationRequest
{
    XAmzTarget = XAmzTargetPutProtocolsList.Awsfms20180101PutProtocolsList,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutProtocolsListOperationRequest](src/AmazonFirewallManager/Requests/ProtocolsList/PutProtocolsListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutProtocolsListError](src/AmazonFirewallManager/Errors/PutProtocolsListError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutProtocolsListError&gt;&gt; PutProtocolsListAsResult(PutProtocolsListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Resources

> Source: [Resources](src/AmazonFirewallManager/Api/Resources.cs)

<details>
<summary><code>Task BatchAssociateResource(BatchAssociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate resources to a Firewall Manager resource set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.BatchAssociateResource(new BatchAssociateResourceOperationRequest
    {
        XAmzTarget = XAmzTargetFirewallManagementServiceResourcesApi.Awsfms20180101BatchAssociateResource,
    });
}
catch (ApiException<BatchAssociateResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.BatchAssociateResourceAsResult(new BatchAssociateResourceOperationRequest
{
    XAmzTarget = XAmzTargetFirewallManagementServiceResourcesApi.Awsfms20180101BatchAssociateResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchAssociateResourceOperationRequest](src/AmazonFirewallManager/Requests/Resources/BatchAssociateResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateResourceError](src/AmazonFirewallManager/Errors/BatchAssociateResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchAssociateResourceError&gt;&gt; BatchAssociateResourceAsResult(BatchAssociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchDisassociateResource(BatchDisassociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates resources from a Firewall Manager resource set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.BatchDisassociateResource(new BatchDisassociateResourceOperationRequest
    {
        XAmzTarget = XAmzTargetBatchDisassociateResource.Awsfms20180101BatchDisassociateResource,
    });
}
catch (ApiException<BatchDisassociateResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.BatchDisassociateResourceAsResult(new BatchDisassociateResourceOperationRequest
{
    XAmzTarget = XAmzTargetBatchDisassociateResource.Awsfms20180101BatchDisassociateResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchDisassociateResourceOperationRequest](src/AmazonFirewallManager/Requests/Resources/BatchDisassociateResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateResourceError](src/AmazonFirewallManager/Errors/BatchDisassociateResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchDisassociateResourceError&gt;&gt; BatchDisassociateResourceAsResult(BatchDisassociateResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceSets(ListResourceSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an array of ResourceSetSummary objects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.ListResourceSets(new ListResourceSetsOperationRequest
    {
        XAmzTarget = XAmzTargetListResourceSets.Awsfms20180101ListResourceSets,
    });
}
catch (ApiException<ListResourceSetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.ListResourceSetsAsResult(new ListResourceSetsOperationRequest
{
    XAmzTarget = XAmzTargetListResourceSets.Awsfms20180101ListResourceSets,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceSetsOperationRequest](src/AmazonFirewallManager/Requests/Resources/ListResourceSetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListResourceSetsError](src/AmazonFirewallManager/Errors/ListResourceSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListResourceSetsError&gt;&gt; ListResourceSetsAsResult(ListResourceSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the list of tags for the specified Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.Awsfms20180101ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.ListTagsForResourceAsResult(new ListTagsForResourceOperationRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.Awsfms20180101ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonFirewallManager/Requests/Resources/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonFirewallManager/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutResourceSet(PutResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates the resource set. An Firewall Manager resource set defines the resources to import into an Firewall Manager policy from another Amazon Web Services service.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.PutResourceSet(new PutResourceSetOperationRequest
    {
        XAmzTarget = XAmzTargetPutResourceSet.Awsfms20180101PutResourceSet,
    });
}
catch (ApiException<PutResourceSetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.PutResourceSetAsResult(new PutResourceSetOperationRequest
{
    XAmzTarget = XAmzTargetPutResourceSet.Awsfms20180101PutResourceSet,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourceSetOperationRequest](src/AmazonFirewallManager/Requests/Resources/PutResourceSetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[PutResourceSetError](src/AmazonFirewallManager/Errors/PutResourceSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutResourceSetError&gt;&gt; PutResourceSetAsResult(PutResourceSetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to an Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.Awsfms20180101TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.TagResourceAsResult(new TagResourceOperationRequest
{
    XAmzTarget = XAmzTargetTagResource.Awsfms20180101TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonFirewallManager/Requests/Resources/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonFirewallManager/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from an Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Resources.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.Awsfms20180101UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Resources.UntagResourceAsResult(new UntagResourceOperationRequest
{
    XAmzTarget = XAmzTargetUntagResource.Awsfms20180101UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonFirewallManager/Requests/Resources/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFirewallManager/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonFirewallManager/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

