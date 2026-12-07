using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the ListComplianceStatus operation.
/// </summary>
public sealed record ListComplianceStatusOperationRequest
{
    public required XAmzTargetListComplianceStatus XAmzTarget { get; init; }
}
