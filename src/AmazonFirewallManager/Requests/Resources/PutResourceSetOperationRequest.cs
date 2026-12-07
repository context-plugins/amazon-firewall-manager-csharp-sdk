using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Resources;

/// <summary>
/// The inputs of the PutResourceSet operation.
/// </summary>
public sealed record PutResourceSetOperationRequest
{
    public required XAmzTargetPutResourceSet XAmzTarget { get; init; }
}
