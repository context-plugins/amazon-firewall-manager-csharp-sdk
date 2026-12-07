using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.ProtocolsList;

/// <summary>
/// The inputs of the ListProtocolsLists operation.
/// </summary>
public sealed record ListProtocolsListsOperationRequest
{
    public required XAmzTargetListProtocolsLists XAmzTarget { get; init; }
}
