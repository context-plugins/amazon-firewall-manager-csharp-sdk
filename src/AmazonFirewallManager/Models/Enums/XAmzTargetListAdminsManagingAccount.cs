using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAdminsManagingAccount>))]
public sealed class XAmzTargetListAdminsManagingAccount : OpenStringEnum<XAmzTargetListAdminsManagingAccount>
{
    private XAmzTargetListAdminsManagingAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAdminsManagingAccount Awsfms20180101ListAdminsManagingAccount = new(
        "AWSFMS_20180101.ListAdminsManagingAccount");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListAdminsManagingAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListAdminsManagingAccount => onAwsfms20180101ListAdminsManagingAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListAdminsManagingAccount, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListAdminsManagingAccount) onAwsfms20180101ListAdminsManagingAccount();
        else otherwise(Value);
    }
}
