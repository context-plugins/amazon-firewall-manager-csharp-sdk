using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The remediation action that will be performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RemediationActionType>))]
public sealed class RemediationActionType : OpenStringEnum<RemediationActionType>
{
    private RemediationActionType(string value) : base(value)
    {
    }

    public static readonly RemediationActionType Remove = new("REMOVE");

    public static readonly RemediationActionType Modify = new("MODIFY");

    public TResult Match<TResult>(Func<TResult> onRemove, Func<TResult> onModify, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Remove => onRemove(),
            _ when this == Modify => onModify(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemove, Action onModify, Action<string> otherwise)
    {
        if (this == Remove) onRemove();
        else if (this == Modify) onModify();
        else otherwise(Value);
    }
}
