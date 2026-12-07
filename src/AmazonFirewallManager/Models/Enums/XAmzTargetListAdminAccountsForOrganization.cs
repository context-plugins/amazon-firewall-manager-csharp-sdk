using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAdminAccountsForOrganization>))]
public sealed class XAmzTargetListAdminAccountsForOrganization : OpenStringEnum<XAmzTargetListAdminAccountsForOrganization>
{
    private XAmzTargetListAdminAccountsForOrganization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAdminAccountsForOrganization Awsfms20180101ListAdminAccountsForOrganization = new(
        "AWSFMS_20180101.ListAdminAccountsForOrganization");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListAdminAccountsForOrganization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                Awsfms20180101ListAdminAccountsForOrganization => onAwsfms20180101ListAdminAccountsForOrganization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListAdminAccountsForOrganization, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListAdminAccountsForOrganization) onAwsfms20180101ListAdminAccountsForOrganization();
        else otherwise(Value);
    }
}
