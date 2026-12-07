using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Policies;

/// <summary>
/// The inputs of the ListPolicies operation.
/// </summary>
public sealed record ListPoliciesOperationRequest
{
    public required XAmzTargetListPolicies XAmzTarget { get; init; }
}
