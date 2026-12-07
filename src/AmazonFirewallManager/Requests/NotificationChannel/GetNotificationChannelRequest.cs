using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.NotificationChannel;

/// <summary>
/// The inputs of the GetNotificationChannel operation.
/// </summary>
public sealed record GetNotificationChannelRequest
{
    public required XAmzTargetGetNotificationChannel XAmzTarget { get; init; }
}
