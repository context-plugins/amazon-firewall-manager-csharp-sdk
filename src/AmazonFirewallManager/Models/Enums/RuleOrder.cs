using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Indicates how to manage the order of stateful rule evaluation for the policy. Stateful rules are provided to the rule engine as Suricata compatible strings, and Suricata evaluates them based on certain settings. For more information, see Evaluation order for stateful rules in the Network Firewall Developer Guide. Default: DEFAULT_ACTION_ORDER
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleOrder>))]
public sealed class RuleOrder : OpenStringEnum<RuleOrder>
{
    private RuleOrder(string value) : base(value)
    {
    }

    public static readonly RuleOrder StrictOrder = new("STRICT_ORDER");

    public static readonly RuleOrder DefaultActionOrder = new("DEFAULT_ACTION_ORDER");

    public TResult Match<TResult>(Func<TResult> onStrictOrder,
        Func<TResult> onDefaultActionOrder,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == StrictOrder => onStrictOrder(),
            _ when this == DefaultActionOrder => onDefaultActionOrder(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrictOrder, Action onDefaultActionOrder, Action<string> otherwise)
    {
        if (this == StrictOrder) onStrictOrder();
        else if (this == DefaultActionOrder) onDefaultActionOrder();
        else otherwise(Value);
    }
}
