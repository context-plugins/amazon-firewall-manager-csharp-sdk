using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateThirdPartyFirewall>))]
public sealed class XAmzTargetDisassociateThirdPartyFirewall : OpenStringEnum<XAmzTargetDisassociateThirdPartyFirewall>
{
    private XAmzTargetDisassociateThirdPartyFirewall(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateThirdPartyFirewall Awsfms20180101DisassociateThirdPartyFirewall = new(
        "AWSFMS_20180101.DisassociateThirdPartyFirewall");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DisassociateThirdPartyFirewall,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsfms20180101DisassociateThirdPartyFirewall => onAwsfms20180101DisassociateThirdPartyFirewall(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DisassociateThirdPartyFirewall, Action<string> otherwise)
    {
        if (this == Awsfms20180101DisassociateThirdPartyFirewall) onAwsfms20180101DisassociateThirdPartyFirewall();
        else otherwise(Value);
    }
}
