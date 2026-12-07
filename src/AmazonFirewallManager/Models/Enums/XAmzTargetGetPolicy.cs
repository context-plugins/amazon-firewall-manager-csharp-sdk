using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPolicy>))]
public sealed class XAmzTargetGetPolicy : OpenStringEnum<XAmzTargetGetPolicy>
{
    private XAmzTargetGetPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPolicy Awsfms20180101GetPolicy = new("AWSFMS_20180101.GetPolicy");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetPolicy => onAwsfms20180101GetPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetPolicy, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetPolicy) onAwsfms20180101GetPolicy();
        else otherwise(Value);
    }
}
