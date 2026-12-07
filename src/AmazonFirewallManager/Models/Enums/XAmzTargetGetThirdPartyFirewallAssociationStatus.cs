using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetThirdPartyFirewallAssociationStatus>))]
public sealed class XAmzTargetGetThirdPartyFirewallAssociationStatus : OpenStringEnum<XAmzTargetGetThirdPartyFirewallAssociationStatus>
{
    private XAmzTargetGetThirdPartyFirewallAssociationStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetThirdPartyFirewallAssociationStatus Awsfms20180101GetThirdPartyFirewallAssociationStatus = new(
        "AWSFMS_20180101.GetThirdPartyFirewallAssociationStatus");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetThirdPartyFirewallAssociationStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsfms20180101GetThirdPartyFirewallAssociationStatus => onAwsfms20180101GetThirdPartyFirewallAssociationStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetThirdPartyFirewallAssociationStatus, Action<string> otherwise)
    {
        if (this ==
            Awsfms20180101GetThirdPartyFirewallAssociationStatus) onAwsfms20180101GetThirdPartyFirewallAssociationStatus();
        else otherwise(Value);
    }
}
