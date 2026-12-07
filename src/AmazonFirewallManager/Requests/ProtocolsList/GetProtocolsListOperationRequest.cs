using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.ProtocolsList;

/// <summary>
/// The inputs of the GetProtocolsList operation.
/// </summary>
public sealed record GetProtocolsListOperationRequest
{
    public required XAmzTargetGetProtocolsList XAmzTarget { get; init; }
}
