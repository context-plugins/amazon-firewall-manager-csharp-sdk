using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceComplianceApi>))]
public sealed class XAmzTargetFirewallManagementServiceComplianceApi : OpenStringEnum<XAmzTargetFirewallManagementServiceComplianceApi>
{
    private XAmzTargetFirewallManagementServiceComplianceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceComplianceApi Awsfms20180101GetComplianceDetail = new(
        "AWSFMS_20180101.GetComplianceDetail");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetComplianceDetail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetComplianceDetail => onAwsfms20180101GetComplianceDetail(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetComplianceDetail, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetComplianceDetail) onAwsfms20180101GetComplianceDetail();
        else otherwise(Value);
    }
}
