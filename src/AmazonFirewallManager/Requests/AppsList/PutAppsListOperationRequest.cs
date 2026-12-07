using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.AppsList;

/// <summary>
/// The inputs of the PutAppsList operation.
/// </summary>
public sealed record PutAppsListOperationRequest
{
    public required XAmzTargetPutAppsList XAmzTarget { get; init; }
}
