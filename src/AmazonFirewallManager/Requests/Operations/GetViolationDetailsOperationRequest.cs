using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the GetViolationDetails operation.
/// </summary>
public sealed record GetViolationDetailsOperationRequest
{
    public required XAmzTargetGetViolationDetails XAmzTarget { get; init; }
}
