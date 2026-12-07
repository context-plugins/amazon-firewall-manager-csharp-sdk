using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Indicates how Network Firewall should handle traffic when a network connection breaks midstream. DROP - Fail closed and drop all subsequent traffic going to the firewall. CONTINUE - Continue to apply rules to subsequent traffic without context from traffic before the break. This impacts the behavior of rules that depend on context. For example, with a stateful rule that drops HTTP traffic, Network Firewall won't match subsequent traffic because the it won't have the context from session initialization, which defines the application layer protocol as HTTP. However, a TCP-layer rule using a flow
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamExceptionPolicy>))]
public sealed class StreamExceptionPolicy : OpenStringEnum<StreamExceptionPolicy>
{
    private StreamExceptionPolicy(string value) : base(value)
    {
    }

    public static readonly StreamExceptionPolicy Drop = new("DROP");

    public static readonly StreamExceptionPolicy Continue = new("CONTINUE");

    public static readonly StreamExceptionPolicy Reject = new("REJECT");

    public static readonly StreamExceptionPolicy FmsIgnore = new("FMS_IGNORE");

    public TResult Match<TResult>(Func<TResult> onDrop,
        Func<TResult> onContinue,
        Func<TResult> onReject,
        Func<TResult> onFmsIgnore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Drop => onDrop(),
            _ when this == Continue => onContinue(),
            _ when this == Reject => onReject(),
            _ when this == FmsIgnore => onFmsIgnore(),
            _ => otherwise(Value)
        };

    public void Match(Action onDrop, Action onContinue, Action onReject, Action onFmsIgnore, Action<string> otherwise)
    {
        if (this == Drop) onDrop();
        else if (this == Continue) onContinue();
        else if (this == Reject) onReject();
        else if (this == FmsIgnore) onFmsIgnore();
        else otherwise(Value);
    }
}
