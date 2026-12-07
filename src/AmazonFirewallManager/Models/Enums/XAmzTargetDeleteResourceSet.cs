using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourceSet>))]
public sealed class XAmzTargetDeleteResourceSet : OpenStringEnum<XAmzTargetDeleteResourceSet>
{
    private XAmzTargetDeleteResourceSet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourceSet Awsfms20180101DeleteResourceSet = new(
        "AWSFMS_20180101.DeleteResourceSet");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DeleteResourceSet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DeleteResourceSet => onAwsfms20180101DeleteResourceSet(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DeleteResourceSet, Action<string> otherwise)
    {
        if (this == Awsfms20180101DeleteResourceSet) onAwsfms20180101DeleteResourceSet();
        else otherwise(Value);
    }
}
