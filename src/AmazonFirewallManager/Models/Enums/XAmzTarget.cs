using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget Awsfms20180101AssociateAdminAccount = new(
        "AWSFMS_20180101.AssociateAdminAccount");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101AssociateAdminAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101AssociateAdminAccount => onAwsfms20180101AssociateAdminAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101AssociateAdminAccount, Action<string> otherwise)
    {
        if (this == Awsfms20180101AssociateAdminAccount) onAwsfms20180101AssociateAdminAccount();
        else otherwise(Value);
    }
}
