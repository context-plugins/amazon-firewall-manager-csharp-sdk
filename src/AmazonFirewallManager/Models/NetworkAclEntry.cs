using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record NetworkAclEntry
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IcmpTypeCode")]
    public NetworkAclIcmpTypeCode? IcmpTypeCode { get; init; }

    /// <summary>
    /// The protocol number. A value of "-1" means all protocols.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required string Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRange")]
    public NetworkAclPortRange? PortRange { get; init; }

    /// <summary>
    /// The IPv4 network range to allow or deny, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The IPv6 network range to allow or deny, in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlock")]
    public string? Ipv6CidrBlock { get; init; }

    /// <summary>
    /// Indicates whether to allow or deny the traffic that matches the rule.
    /// </summary>
    [JsonPropertyName("RuleAction")]
    public required RuleAction RuleAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the rule is an egress, or outbound, rule (applied to traffic leaving the subnet). If it's not an egress rule, then it's an ingress, or inbound, rule.
    /// </summary>
    [JsonPropertyName("Egress")]
    public required bool Egress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
