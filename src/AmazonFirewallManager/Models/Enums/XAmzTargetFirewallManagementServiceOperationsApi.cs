using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceOperationsApi>))]
public sealed class XAmzTargetFirewallManagementServiceOperationsApi : OpenStringEnum<XAmzTargetFirewallManagementServiceOperationsApi>
{
    private XAmzTargetFirewallManagementServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceOperationsApi Awsfms20180101AssociateThirdPartyFirewall = new(
        "AWSFMS_20180101.AssociateThirdPartyFirewall");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101AssociateThirdPartyFirewall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101AssociateThirdPartyFirewall => onAwsfms20180101AssociateThirdPartyFirewall(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101AssociateThirdPartyFirewall, Action<string> otherwise)
    {
        if (this == Awsfms20180101AssociateThirdPartyFirewall) onAwsfms20180101AssociateThirdPartyFirewall();
        else otherwise(Value);
    }
}
