using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Compliance;

/// <summary>
/// The inputs of the GetComplianceDetail operation.
/// </summary>
public sealed record GetComplianceDetailOperationRequest
{
    public required XAmzTargetFirewallManagementServiceComplianceApi XAmzTarget { get; init; }
}
