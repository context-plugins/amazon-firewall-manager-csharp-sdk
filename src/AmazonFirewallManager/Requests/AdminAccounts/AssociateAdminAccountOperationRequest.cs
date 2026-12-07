using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AdminAccounts;

/// <summary>
/// The inputs of the AssociateAdminAccount operation.
/// </summary>
public sealed record AssociateAdminAccountOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
