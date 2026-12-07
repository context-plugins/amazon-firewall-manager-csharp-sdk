using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Resources;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceOperationRequest
{
    public required XAmzTargetUntagResource XAmzTarget { get; init; }
}
