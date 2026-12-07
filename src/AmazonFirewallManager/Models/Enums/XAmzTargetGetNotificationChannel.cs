using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetNotificationChannel>))]
public sealed class XAmzTargetGetNotificationChannel : OpenStringEnum<XAmzTargetGetNotificationChannel>
{
    private XAmzTargetGetNotificationChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetNotificationChannel Awsfms20180101GetNotificationChannel = new(
        "AWSFMS_20180101.GetNotificationChannel");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetNotificationChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetNotificationChannel => onAwsfms20180101GetNotificationChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetNotificationChannel, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetNotificationChannel) onAwsfms20180101GetNotificationChannel();
        else otherwise(Value);
    }
}
