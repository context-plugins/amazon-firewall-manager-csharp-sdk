using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPolicy>))]
public sealed class XAmzTargetPutPolicy : OpenStringEnum<XAmzTargetPutPolicy>
{
    private XAmzTargetPutPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPolicy Awsfms20180101PutPolicy = new("AWSFMS_20180101.PutPolicy");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutPolicy => onAwsfms20180101PutPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutPolicy, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutPolicy) onAwsfms20180101PutPolicy();
        else otherwise(Value);
    }
}
