using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListThirdPartyFirewallFirewallPolicies>))]
public sealed class XAmzTargetListThirdPartyFirewallFirewallPolicies : OpenStringEnum<XAmzTargetListThirdPartyFirewallFirewallPolicies>
{
    private XAmzTargetListThirdPartyFirewallFirewallPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListThirdPartyFirewallFirewallPolicies Awsfms20180101ListThirdPartyFirewallFirewallPolicies = new(
        "AWSFMS_20180101.ListThirdPartyFirewallFirewallPolicies");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListThirdPartyFirewallFirewallPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsfms20180101ListThirdPartyFirewallFirewallPolicies => onAwsfms20180101ListThirdPartyFirewallFirewallPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListThirdPartyFirewallFirewallPolicies, Action<string> otherwise)
    {
        if (this ==
            Awsfms20180101ListThirdPartyFirewallFirewallPolicies) onAwsfms20180101ListThirdPartyFirewallFirewallPolicies();
        else otherwise(Value);
    }
}
