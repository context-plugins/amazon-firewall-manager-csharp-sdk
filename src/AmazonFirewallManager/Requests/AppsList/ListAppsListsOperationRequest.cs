using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AppsList;

/// <summary>
/// The inputs of the ListAppsLists operation.
/// </summary>
public sealed record ListAppsListsOperationRequest
{
    public required XAmzTargetListAppsLists XAmzTarget { get; init; }
}
