using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetResourceSet>))]
public sealed class XAmzTargetGetResourceSet : OpenStringEnum<XAmzTargetGetResourceSet>
{
    private XAmzTargetGetResourceSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetResourceSet Awsfms20180101GetResourceSet = new(
        "AWSFMS_20180101.GetResourceSet");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetResourceSet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetResourceSet => onAwsfms20180101GetResourceSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetResourceSet, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetResourceSet) onAwsfms20180101GetResourceSet();
        else otherwise(Value);
    }
}
