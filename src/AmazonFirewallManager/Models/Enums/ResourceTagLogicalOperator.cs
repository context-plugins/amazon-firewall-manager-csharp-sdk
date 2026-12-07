using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Specifies whether to combine multiple resource tags with AND, so that a resource must have all tags to be included or excluded, or OR, so that a resource must have at least one tag. Default: AND
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTagLogicalOperator>))]
public sealed class ResourceTagLogicalOperator : OpenStringEnum<ResourceTagLogicalOperator>
{
    private ResourceTagLogicalOperator(string value) : base(value)
    {
    }

    public static readonly ResourceTagLogicalOperator And = new("AND");

    public static readonly ResourceTagLogicalOperator Or = new("OR");

    public TResult Match<TResult>(Func<TResult> onAnd, Func<TResult> onOr, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
