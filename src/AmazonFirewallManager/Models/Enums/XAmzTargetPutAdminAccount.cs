using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAdminAccount>))]
public sealed class XAmzTargetPutAdminAccount : OpenStringEnum<XAmzTargetPutAdminAccount>
{
    private XAmzTargetPutAdminAccount(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAdminAccount Awsfms20180101PutAdminAccount = new(
        "AWSFMS_20180101.PutAdminAccount");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutAdminAccount, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutAdminAccount => onAwsfms20180101PutAdminAccount(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutAdminAccount, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutAdminAccount) onAwsfms20180101PutAdminAccount();
        else otherwise(Value);
    }
}
