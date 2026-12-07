using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AppsList;

/// <summary>
/// The inputs of the DeleteAppsList operation.
/// </summary>
public sealed record DeleteAppsListOperationRequest
{
    public required XAmzTargetFirewallManagementServiceAppsListApi XAmzTarget { get; init; }
}
