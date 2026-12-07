using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AdminAccounts;

/// <summary>
/// The inputs of the ListAdminAccountsForOrganization operation.
/// </summary>
public sealed record ListAdminAccountsForOrganizationOperationRequest
{
    public required XAmzTargetListAdminAccountsForOrganization XAmzTarget { get; init; }
}
