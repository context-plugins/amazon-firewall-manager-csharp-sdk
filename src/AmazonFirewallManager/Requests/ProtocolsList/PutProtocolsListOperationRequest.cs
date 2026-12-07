using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.ProtocolsList;

/// <summary>
/// The inputs of the PutProtocolsList operation.
/// </summary>
public sealed record PutProtocolsListOperationRequest
{
    public required XAmzTargetPutProtocolsList XAmzTarget { get; init; }
}
