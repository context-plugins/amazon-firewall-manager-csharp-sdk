using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the AssociateThirdPartyFirewall operation.
/// </summary>
public sealed record AssociateThirdPartyFirewallOperationRequest
{
    public required XAmzTargetFirewallManagementServiceOperationsApi XAmzTarget { get; init; }
}
