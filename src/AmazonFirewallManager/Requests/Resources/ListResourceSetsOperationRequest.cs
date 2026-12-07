using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Resources;

/// <summary>
/// The inputs of the ListResourceSets operation.
/// </summary>
public sealed record ListResourceSetsOperationRequest
{
    public required XAmzTargetListResourceSets XAmzTarget { get; init; }
}
