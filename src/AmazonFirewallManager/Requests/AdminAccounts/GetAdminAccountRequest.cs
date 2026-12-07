using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AdminAccounts;

/// <summary>
/// The inputs of the GetAdminAccount operation.
/// </summary>
public sealed record GetAdminAccountRequest
{
    public required XAmzTargetGetAdminAccount XAmzTarget { get; init; }
}
