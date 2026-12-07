using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceMemberAccountsApi>))]
public sealed class XAmzTargetFirewallManagementServiceMemberAccountsApi : OpenStringEnum<XAmzTargetFirewallManagementServiceMemberAccountsApi>
{
    private XAmzTargetFirewallManagementServiceMemberAccountsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceMemberAccountsApi Awsfms20180101ListMemberAccounts = new(
        "AWSFMS_20180101.ListMemberAccounts");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListMemberAccounts, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListMemberAccounts => onAwsfms20180101ListMemberAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListMemberAccounts, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListMemberAccounts) onAwsfms20180101ListMemberAccounts();
        else otherwise(Value);
    }
}
