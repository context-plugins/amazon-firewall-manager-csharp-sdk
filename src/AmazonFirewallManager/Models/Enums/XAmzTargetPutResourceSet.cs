using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourceSet>))]
public sealed class XAmzTargetPutResourceSet : OpenStringEnum<XAmzTargetPutResourceSet>
{
    private XAmzTargetPutResourceSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourceSet Awsfms20180101PutResourceSet = new(
        "AWSFMS_20180101.PutResourceSet");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutResourceSet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutResourceSet => onAwsfms20180101PutResourceSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutResourceSet, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutResourceSet) onAwsfms20180101PutResourceSet();
        else otherwise(Value);
    }
}
