using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AdminAccounts;

/// <summary>
/// The inputs of the DisassociateAdminAccount operation.
/// </summary>
public sealed record DisassociateAdminAccountRequest
{
    public required XAmzTargetDisassociateAdminAccount XAmzTarget { get; init; }
}
