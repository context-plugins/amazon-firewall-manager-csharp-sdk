using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the ListDiscoveredResources operation.
/// </summary>
public sealed record ListDiscoveredResourcesOperationRequest
{
    public required XAmzTargetListDiscoveredResources XAmzTarget { get; init; }
}
