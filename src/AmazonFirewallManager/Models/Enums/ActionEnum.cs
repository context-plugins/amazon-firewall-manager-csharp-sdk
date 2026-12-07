using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The action that changes the rule group from DROP to ALERT. This only applies to managed rule groups.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum DropToAlert = new("DROP_TO_ALERT");

    public TResult Match<TResult>(Func<TResult> onDropToAlert, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DropToAlert => onDropToAlert(),
            _ => otherwise(Value)
        };

    public void Match(Action onDropToAlert, Action<string> otherwise)
    {
        if (this == DropToAlert) onDropToAlert();
        else otherwise(Value);
    }
}
