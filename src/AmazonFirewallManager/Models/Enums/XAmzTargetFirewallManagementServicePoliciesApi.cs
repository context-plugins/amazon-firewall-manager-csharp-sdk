using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServicePoliciesApi>))]
public sealed class XAmzTargetFirewallManagementServicePoliciesApi : OpenStringEnum<XAmzTargetFirewallManagementServicePoliciesApi>
{
    private XAmzTargetFirewallManagementServicePoliciesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServicePoliciesApi Awsfms20180101DeletePolicy = new(
        "AWSFMS_20180101.DeletePolicy");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DeletePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DeletePolicy => onAwsfms20180101DeletePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DeletePolicy, Action<string> otherwise)
    {
        if (this == Awsfms20180101DeletePolicy) onAwsfms20180101DeletePolicy();
        else otherwise(Value);
    }
}
