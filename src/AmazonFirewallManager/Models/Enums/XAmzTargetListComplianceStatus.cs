using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListComplianceStatus>))]
public sealed class XAmzTargetListComplianceStatus : OpenStringEnum<XAmzTargetListComplianceStatus>
{
    private XAmzTargetListComplianceStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListComplianceStatus Awsfms20180101ListComplianceStatus = new(
        "AWSFMS_20180101.ListComplianceStatus");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListComplianceStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListComplianceStatus => onAwsfms20180101ListComplianceStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListComplianceStatus, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListComplianceStatus) onAwsfms20180101ListComplianceStatus();
        else otherwise(Value);
    }
}
