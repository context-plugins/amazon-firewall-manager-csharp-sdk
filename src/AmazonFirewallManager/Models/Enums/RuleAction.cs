using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Indicates whether to allow or deny the traffic that matches the rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleAction>))]
public sealed class RuleAction : OpenStringEnum<RuleAction>
{
    private RuleAction(string value) : base(value)
    {
    }

    public static readonly RuleAction Allow = new("allow");

    public static readonly RuleAction Deny = new("deny");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onDeny, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
