using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the GetThirdPartyFirewallAssociationStatus operation.
/// </summary>
public sealed record GetThirdPartyFirewallAssociationStatusOperationRequest
{
    public required XAmzTargetGetThirdPartyFirewallAssociationStatus XAmzTarget { get; init; }
}
