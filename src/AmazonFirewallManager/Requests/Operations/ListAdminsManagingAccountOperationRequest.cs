using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.Operations;

/// <summary>
/// The inputs of the ListAdminsManagingAccount operation.
/// </summary>
public sealed record ListAdminsManagingAccountOperationRequest
{
    public required XAmzTargetListAdminsManagingAccount XAmzTarget { get; init; }
}
