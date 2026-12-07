using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetViolationDetails>))]
public sealed class XAmzTargetGetViolationDetails : OpenStringEnum<XAmzTargetGetViolationDetails>
{
    private XAmzTargetGetViolationDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetViolationDetails Awsfms20180101GetViolationDetails = new(
        "AWSFMS_20180101.GetViolationDetails");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101GetViolationDetails, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101GetViolationDetails => onAwsfms20180101GetViolationDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101GetViolationDetails, Action<string> otherwise)
    {
        if (this == Awsfms20180101GetViolationDetails) onAwsfms20180101GetViolationDetails();
        else otherwise(Value);
    }
}
