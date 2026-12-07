using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutProtocolsList>))]
public sealed class XAmzTargetPutProtocolsList : OpenStringEnum<XAmzTargetPutProtocolsList>
{
    private XAmzTargetPutProtocolsList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutProtocolsList Awsfms20180101PutProtocolsList = new(
        "AWSFMS_20180101.PutProtocolsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutProtocolsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutProtocolsList => onAwsfms20180101PutProtocolsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutProtocolsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutProtocolsList) onAwsfms20180101PutProtocolsList();
        else otherwise(Value);
    }
}
