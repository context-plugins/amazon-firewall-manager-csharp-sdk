using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the GetAdminScope operation.
/// </summary>
public sealed record GetAdminScopeOperationRequest
{
    public required XAmzTargetGetAdminScope XAmzTarget { get; init; }
}
