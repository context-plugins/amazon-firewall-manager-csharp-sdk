using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AdminAccounts;

/// <summary>
/// The inputs of the PutAdminAccount operation.
/// </summary>
public sealed record PutAdminAccountOperationRequest
{
    public required XAmzTargetPutAdminAccount XAmzTarget { get; init; }
}
