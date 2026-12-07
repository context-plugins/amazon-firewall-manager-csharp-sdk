using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the ListResourceSetResources operation.
/// </summary>
public sealed record ListResourceSetResourcesOperationRequest
{
    public required XAmzTargetListResourceSetResources XAmzTarget { get; init; }
}
