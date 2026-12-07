using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateAdminAccount>))]
public sealed class XAmzTargetDisassociateAdminAccount : OpenStringEnum<XAmzTargetDisassociateAdminAccount>
{
    private XAmzTargetDisassociateAdminAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateAdminAccount Awsfms20180101DisassociateAdminAccount = new(
        "AWSFMS_20180101.DisassociateAdminAccount");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DisassociateAdminAccount,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DisassociateAdminAccount => onAwsfms20180101DisassociateAdminAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DisassociateAdminAccount, Action<string> otherwise)
    {
        if (this == Awsfms20180101DisassociateAdminAccount) onAwsfms20180101DisassociateAdminAccount();
        else otherwise(Value);
    }
}
