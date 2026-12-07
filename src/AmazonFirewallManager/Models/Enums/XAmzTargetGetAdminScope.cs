using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAdminScope>))]
public sealed class XAmzTargetGetAdminScope : OpenStringEnum<XAmzTargetGetAdminScope>
{
    private XAmzTargetGetAdminScope(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAdminScope Awsfms20180101GetAdminScope = new("AWSFMS_20180101.GetAdminScope");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetAdminScope, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetAdminScope => onAwsfms20180101GetAdminScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetAdminScope, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetAdminScope) onAwsfms20180101GetAdminScope();
        else otherwise(Value);
    }
}
