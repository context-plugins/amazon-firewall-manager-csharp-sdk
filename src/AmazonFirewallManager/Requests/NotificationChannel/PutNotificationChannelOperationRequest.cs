using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Requests.NotificationChannel;

/// <summary>
/// The inputs of the PutNotificationChannel operation.
/// </summary>
public sealed record PutNotificationChannelOperationRequest
{
    public required XAmzTargetPutNotificationChannel XAmzTarget { get; init; }
}
