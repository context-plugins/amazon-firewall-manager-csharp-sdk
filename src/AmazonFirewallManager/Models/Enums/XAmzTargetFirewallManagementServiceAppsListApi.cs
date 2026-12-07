using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetFirewallManagementServiceAppsListApi>))]
public sealed class XAmzTargetFirewallManagementServiceAppsListApi : OpenStringEnum<XAmzTargetFirewallManagementServiceAppsListApi>
{
    private XAmzTargetFirewallManagementServiceAppsListApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetFirewallManagementServiceAppsListApi Awsfms20180101DeleteAppsList = new(
        "AWSFMS_20180101.DeleteAppsList");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101DeleteAppsList, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101DeleteAppsList => onAwsfms20180101DeleteAppsList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101DeleteAppsList, Action<string> otherwise)
    {
        if (this == Awsfms20180101DeleteAppsList) onAwsfms20180101DeleteAppsList();
        else otherwise(Value);
    }
}
