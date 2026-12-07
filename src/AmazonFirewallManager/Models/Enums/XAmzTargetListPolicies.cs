using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPolicies>))]
public sealed class XAmzTargetListPolicies : OpenStringEnum<XAmzTargetListPolicies>
{
    private XAmzTargetListPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPolicies Awsfms20180101ListPolicies = new("AWSFMS_20180101.ListPolicies");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListPolicies, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListPolicies => onAwsfms20180101ListPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListPolicies, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListPolicies) onAwsfms20180101ListPolicies();
        else otherwise(Value);
    }
}
