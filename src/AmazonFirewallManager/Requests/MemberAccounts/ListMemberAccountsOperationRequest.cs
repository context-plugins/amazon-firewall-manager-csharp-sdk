using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.MemberAccounts;

/// <summary>
/// The inputs of the ListMemberAccounts operation.
/// </summary>
public sealed record ListMemberAccountsOperationRequest
{
    public required XAmzTargetFirewallManagementServiceMemberAccountsApi XAmzTarget { get; init; }
}
