using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutNotificationChannel>))]
public sealed class XAmzTargetPutNotificationChannel : OpenStringEnum<XAmzTargetPutNotificationChannel>
{
    private XAmzTargetPutNotificationChannel(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutNotificationChannel Awsfms20180101PutNotificationChannel = new(
        "AWSFMS_20180101.PutNotificationChannel");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutNotificationChannel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutNotificationChannel => onAwsfms20180101PutNotificationChannel(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutNotificationChannel, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutNotificationChannel) onAwsfms20180101PutNotificationChannel();
        else otherwise(Value);
    }
}
