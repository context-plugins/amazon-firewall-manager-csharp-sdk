using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListResourceSetResources>))]
public sealed class XAmzTargetListResourceSetResources : OpenStringEnum<XAmzTargetListResourceSetResources>
{
    private XAmzTargetListResourceSetResources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListResourceSetResources Awsfms20180101ListResourceSetResources = new(
        "AWSFMS_20180101.ListResourceSetResources");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListResourceSetResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListResourceSetResources => onAwsfms20180101ListResourceSetResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListResourceSetResources, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListResourceSetResources) onAwsfms20180101ListResourceSetResources();
        else otherwise(Value);
    }
}
