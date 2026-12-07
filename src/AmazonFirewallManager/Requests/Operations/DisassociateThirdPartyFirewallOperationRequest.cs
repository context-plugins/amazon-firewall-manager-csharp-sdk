using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateThirdPartyFirewall operation.
/// </summary>
public sealed record DisassociateThirdPartyFirewallOperationRequest
{
    public required XAmzTargetDisassociateThirdPartyFirewall XAmzTarget { get; init; }
}
