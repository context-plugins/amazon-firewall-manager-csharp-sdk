using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the GetProtectionStatus operation.
/// </summary>
public sealed record GetProtectionStatusOperationRequest
{
    public required XAmzTargetGetProtectionStatus XAmzTarget { get; init; }
}
