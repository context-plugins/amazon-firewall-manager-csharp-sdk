using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// The type of destination for the route.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType Ipv4 = new("IPV4");

    public static readonly DestinationType Ipv6 = new("IPV6");

    public static readonly DestinationType PrefixList = new("PREFIX_LIST");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onIpv6,
        Func<TResult> onPrefixList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == PrefixList => onPrefixList(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action onPrefixList, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else if (this == PrefixList) onPrefixList();
        else otherwise(Value);
    }
}
