using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceProtocolsListApi>))]
public sealed class XAmzTargetFirewallManagementServiceProtocolsListApi : OpenStringEnum<XAmzTargetFirewallManagementServiceProtocolsListApi>
{
    private XAmzTargetFirewallManagementServiceProtocolsListApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceProtocolsListApi Awsfms20180101DeleteProtocolsList = new(
        "AWSFMS_20180101.DeleteProtocolsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DeleteProtocolsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DeleteProtocolsList => onAwsfms20180101DeleteProtocolsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DeleteProtocolsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101DeleteProtocolsList) onAwsfms20180101DeleteProtocolsList();
        else otherwise(Value);
    }
}
