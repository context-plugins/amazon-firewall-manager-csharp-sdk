using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.ProtocolsList;

/// <summary>
/// The inputs of the DeleteProtocolsList operation.
/// </summary>
public sealed record DeleteProtocolsListOperationRequest
{
    public required XAmzTargetFirewallManagementServiceProtocolsListApi XAmzTarget { get; init; }
}
