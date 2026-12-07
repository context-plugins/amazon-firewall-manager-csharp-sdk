using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the GetResourceSet operation.
/// </summary>
public sealed record GetResourceSetOperationRequest
{
    public required XAmzTargetGetResourceSet XAmzTarget { get; init; }
}
