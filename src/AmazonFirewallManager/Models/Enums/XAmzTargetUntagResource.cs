using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource Awsfms20180101UntagResource = new("AWSFMS_20180101.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101UntagResource => onAwsfms20180101UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101UntagResource, Action<string> otherwise)
    {
        if (this == Awsfms20180101UntagResource) onAwsfms20180101UntagResource();
        else otherwise(Value);
    }
}
