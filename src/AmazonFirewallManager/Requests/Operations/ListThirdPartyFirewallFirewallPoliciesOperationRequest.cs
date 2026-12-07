using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the ListThirdPartyFirewallFirewallPolicies operation.
/// </summary>
public sealed record ListThirdPartyFirewallFirewallPoliciesOperationRequest
{
    public required XAmzTargetListThirdPartyFirewallFirewallPolicies XAmzTarget { get; init; }
}
