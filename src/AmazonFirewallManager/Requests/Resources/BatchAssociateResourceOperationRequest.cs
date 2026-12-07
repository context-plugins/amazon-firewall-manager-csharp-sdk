using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Resources;

/// <summary>
/// The inputs of the BatchAssociateResource operation.
/// </summary>
public sealed record BatchAssociateResourceOperationRequest
{
    public required XAmzTargetFirewallManagementServiceResourcesApi XAmzTarget { get; init; }
}
