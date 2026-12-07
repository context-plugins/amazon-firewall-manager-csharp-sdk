using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The reason the resource's association could not be updated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason NotValidArn = new("NOT_VALID_ARN");

    public static readonly Reason NotValidPartition = new("NOT_VALID_PARTITION");

    public static readonly Reason NotValidRegion = new("NOT_VALID_REGION");

    public static readonly Reason NotValidService = new("NOT_VALID_SERVICE");

    public static readonly Reason NotValidResourceType = new("NOT_VALID_RESOURCE_TYPE");

    public static readonly Reason NotValidAccountId = new("NOT_VALID_ACCOUNT_ID");

    public TResult Match<TResult>(Func<TResult> onNotValidArn,
        Func<TResult> onNotValidPartition,
        Func<TResult> onNotValidRegion,
        Func<TResult> onNotValidService,
        Func<TResult> onNotValidResourceType,
        Func<TResult> onNotValidAccountId,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotValidArn => onNotValidArn(),
            _ when this == NotValidPartition => onNotValidPartition(),
            _ when this == NotValidRegion => onNotValidRegion(),
            _ when this == NotValidService => onNotValidService(),
            _ when this == NotValidResourceType => onNotValidResourceType(),
            _ when this == NotValidAccountId => onNotValidAccountId(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotValidArn,
        Action onNotValidPartition,
        Action onNotValidRegion,
        Action onNotValidService,
        Action onNotValidResourceType,
        Action onNotValidAccountId,
        Action<string> otherwise)
    {
        if (this == NotValidArn) onNotValidArn();
        else if (this == NotValidPartition) onNotValidPartition();
        else if (this == NotValidRegion) onNotValidRegion();
        else if (this == NotValidService) onNotValidService();
        else if (this == NotValidResourceType) onNotValidResourceType();
        else if (this == NotValidAccountId) onNotValidAccountId();
        else otherwise(Value);
    }
}
