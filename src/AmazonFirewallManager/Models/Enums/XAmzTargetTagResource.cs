using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource Awsfms20180101TagResource = new("AWSFMS_20180101.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101TagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101TagResource => onAwsfms20180101TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101TagResource, Action<string> otherwise)
    {
        if (this == Awsfms20180101TagResource) onAwsfms20180101TagResource();
        else otherwise(Value);
    }
}
