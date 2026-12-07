using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAppsLists>))]
public sealed class XAmzTargetListAppsLists : OpenStringEnum<XAmzTargetListAppsLists>
{
    private XAmzTargetListAppsLists(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAppsLists Awsfms20180101ListAppsLists = new("AWSFMS_20180101.ListAppsLists");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101ListAppsLists, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101ListAppsLists => onAwsfms20180101ListAppsLists(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101ListAppsLists, Action<string> otherwise)
    {
        if (this == Awsfms20180101ListAppsLists) onAwsfms20180101ListAppsLists();
        else otherwise(Value);
    }
}
