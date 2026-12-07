using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Policies;

/// <summary>
/// The inputs of the PutPolicy operation.
/// </summary>
public sealed record PutPolicyOperationRequest
{
    public required XAmzTargetPutPolicy XAmzTarget { get; init; }
}
