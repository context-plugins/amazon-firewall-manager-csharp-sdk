using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListProtocolsLists>))]
public sealed class XAmzTargetListProtocolsLists : OpenStringEnum<XAmzTargetListProtocolsLists>
{
    private XAmzTargetListProtocolsLists(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListProtocolsLists Awsfms20180101ListProtocolsLists = new(
        "AWSFMS_20180101.ListProtocolsLists");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListProtocolsLists, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListProtocolsLists => onAwsfms20180101ListProtocolsLists(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListProtocolsLists, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListProtocolsLists) onAwsfms20180101ListProtocolsLists();
        else otherwise(Value);
    }
}
