using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyOperationRequest
{
    public required XAmzTargetGetPolicy XAmzTarget { get; init; }
}
