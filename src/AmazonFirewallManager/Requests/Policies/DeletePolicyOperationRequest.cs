using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyOperationRequest
{
    public required XAmzTargetFirewallManagementServicePoliciesApi XAmzTarget { get; init; }
}
