using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetProtocolsList>))]
public sealed class XAmzTargetGetProtocolsList : OpenStringEnum<XAmzTargetGetProtocolsList>
{
    private XAmzTargetGetProtocolsList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetProtocolsList Awsfms20180101GetProtocolsList = new(
        "AWSFMS_20180101.GetProtocolsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetProtocolsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetProtocolsList => onAwsfms20180101GetProtocolsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetProtocolsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetProtocolsList) onAwsfms20180101GetProtocolsList();
        else otherwise(Value);
    }
}
