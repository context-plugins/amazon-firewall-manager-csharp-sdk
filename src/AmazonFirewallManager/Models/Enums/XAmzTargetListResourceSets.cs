using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListResourceSets>))]
public sealed class XAmzTargetListResourceSets : OpenStringEnum<XAmzTargetListResourceSets>
{
    private XAmzTargetListResourceSets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListResourceSets Awsfms20180101ListResourceSets = new(
        "AWSFMS_20180101.ListResourceSets");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListResourceSets, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListResourceSets => onAwsfms20180101ListResourceSets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListResourceSets, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListResourceSets) onAwsfms20180101ListResourceSets();
        else otherwise(Value);
    }
}
