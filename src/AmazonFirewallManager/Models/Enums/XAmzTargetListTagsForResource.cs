using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource Awsfms20180101ListTagsForResource = new(
        "AWSFMS_20180101.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListTagsForResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListTagsForResource => onAwsfms20180101ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListTagsForResource, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListTagsForResource) onAwsfms20180101ListTagsForResource();
        else otherwise(Value);
    }
}
