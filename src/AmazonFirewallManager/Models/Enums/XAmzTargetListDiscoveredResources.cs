using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDiscoveredResources>))]
public sealed class XAmzTargetListDiscoveredResources : OpenStringEnum<XAmzTargetListDiscoveredResources>
{
    private XAmzTargetListDiscoveredResources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDiscoveredResources Awsfms20180101ListDiscoveredResources = new(
        "AWSFMS_20180101.ListDiscoveredResources");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListDiscoveredResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListDiscoveredResources => onAwsfms20180101ListDiscoveredResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListDiscoveredResources, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListDiscoveredResources) onAwsfms20180101ListDiscoveredResources();
        else otherwise(Value);
    }
}
