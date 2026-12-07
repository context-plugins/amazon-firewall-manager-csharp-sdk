using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.NotificationChannel;

/// <summary>
/// The inputs of the DeleteNotificationChannel operation.
/// </summary>
public sealed record DeleteNotificationChannelRequest
{
    public required XAmzTargetFirewallManagementServiceNotificationChannelApi XAmzTarget { get; init; }
}
