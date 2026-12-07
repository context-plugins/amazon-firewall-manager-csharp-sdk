using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetBatchDisassociateResource>))]
public sealed class XAmzTargetBatchDisassociateResource : OpenStringEnum<XAmzTargetBatchDisassociateResource>
{
    private XAmzTargetBatchDisassociateResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetBatchDisassociateResource Awsfms20180101BatchDisassociateResource = new(
        "AWSFMS_20180101.BatchDisassociateResource");

    public TResult Match<TResult>(Func<TResult> onAwsfms20180101BatchDisassociateResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Awsfms20180101BatchDisassociateResource => onAwsfms20180101BatchDisassociateResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsfms20180101BatchDisassociateResource, Action<string> otherwise)
    {
        if (this == Awsfms20180101BatchDisassociateResource) onAwsfms20180101BatchDisassociateResource();
        else otherwise(Value);
    }
}
