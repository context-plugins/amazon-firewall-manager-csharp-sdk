using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAppsList>))]
public sealed class XAmzTargetGetAppsList : OpenStringEnum<XAmzTargetGetAppsList>
{
    private XAmzTargetGetAppsList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAppsList Awsfms20180101GetAppsList = new("AWSFMS_20180101.GetAppsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetAppsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetAppsList => onAwsfms20180101GetAppsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetAppsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetAppsList) onAwsfms20180101GetAppsList();
        else otherwise(Value);
    }
}
