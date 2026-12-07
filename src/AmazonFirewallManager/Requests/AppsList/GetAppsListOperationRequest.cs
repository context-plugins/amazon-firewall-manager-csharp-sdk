using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AppsList;

/// <summary>
/// The inputs of the GetAppsList operation.
/// </summary>
public sealed record GetAppsListOperationRequest
{
    public required XAmzTargetGetAppsList XAmzTarget { get; init; }
}
