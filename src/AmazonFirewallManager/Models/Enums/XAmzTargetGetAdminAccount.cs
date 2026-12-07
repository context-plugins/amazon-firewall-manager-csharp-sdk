using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAdminAccount>))]
public sealed class XAmzTargetGetAdminAccount : OpenStringEnum<XAmzTargetGetAdminAccount>
{
    private XAmzTargetGetAdminAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAdminAccount Awsfms20180101GetAdminAccount = new(
        "AWSFMS_20180101.GetAdminAccount");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetAdminAccount, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetAdminAccount => onAwsfms20180101GetAdminAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetAdminAccount, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetAdminAccount) onAwsfms20180101GetAdminAccount();
        else otherwise(Value);
    }
}
