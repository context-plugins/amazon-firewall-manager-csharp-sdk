using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAppsList>))]
public sealed class XAmzTargetPutAppsList : OpenStringEnum<XAmzTargetPutAppsList>
{
    private XAmzTargetPutAppsList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAppsList Awsfms20180101PutAppsList = new("AWSFMS_20180101.PutAppsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101PutAppsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101PutAppsList => onAwsfms20180101PutAppsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101PutAppsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101PutAppsList) onAwsfms20180101PutAppsList();
        else otherwise(Value);
    }
}
