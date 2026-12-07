using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceResourcesApi>))]
public sealed class XAmzTargetFirewallManagementServiceResourcesApi : OpenStringEnum<XAmzTargetFirewallManagementServiceResourcesApi>
{
    private XAmzTargetFirewallManagementServiceResourcesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceResourcesApi Awsfms20180101BatchAssociateResource = new(
        "AWSFMS_20180101.BatchAssociateResource");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101BatchAssociateResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101BatchAssociateResource => onAwsfms20180101BatchAssociateResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101BatchAssociateResource, Action<string> otherwise)
    {
        if (this == Awsfms20180101BatchAssociateResource) onAwsfms20180101BatchAssociateResource();
        else otherwise(Value);
    }
}
