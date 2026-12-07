using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Resources;

/// <summary>
/// The inputs of the BatchDisassociateResource operation.
/// </summary>
public sealed record BatchDisassociateResourceOperationRequest
{
    public required XAmzTargetBatchDisassociateResource XAmzTarget { get; init; }
}
