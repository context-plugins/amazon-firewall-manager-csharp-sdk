using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetProtectionStatus>))]
public sealed class XAmzTargetGetProtectionStatus : OpenStringEnum<XAmzTargetGetProtectionStatus>
{
    private XAmzTargetGetProtectionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetProtectionStatus Awsfms20180101GetProtectionStatus = new(
        "AWSFMS_20180101.GetProtectionStatus");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetProtectionStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetProtectionStatus => onAwsfms20180101GetProtectionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetProtectionStatus, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetProtectionStatus) onAwsfms20180101GetProtectionStatus();
        else otherwise(Value);
    }
}
