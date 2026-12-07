using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the DeleteResourceSet operation.
/// </summary>
public sealed record DeleteResourceSetOperationRequest
{
    public required XAmzTargetDeleteResourceSet XAmzTarget { get; init; }
}
