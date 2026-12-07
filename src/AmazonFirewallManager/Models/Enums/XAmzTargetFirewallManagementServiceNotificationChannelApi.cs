using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceNotificationChannelApi>))]
public sealed class XAmzTargetFirewallManagementServiceNotificationChannelApi : OpenStringEnum<XAmzTargetFirewallManagementServiceNotificationChannelApi>
{
    private XAmzTargetFirewallManagementServiceNotificationChannelApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceNotificationChannelApi Awsfms20180101DeleteNotificationChannel = new(
        "AWSFMS_20180101.DeleteNotificationChannel");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DeleteNotificationChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DeleteNotificationChannel => onAwsfms20180101DeleteNotificationChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DeleteNotificationChannel, Action<string> otherwise)
    {
        if (this == Awsfms20180101DeleteNotificationChannel) onAwsfms20180101DeleteNotificationChannel();
        else otherwise(Value);
    }
}
