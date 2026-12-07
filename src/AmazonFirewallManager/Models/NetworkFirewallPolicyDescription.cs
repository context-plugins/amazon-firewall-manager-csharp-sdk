using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkFirewallPolicyDescription
{
    /// <summary>
    /// The stateless rule groups that are used in the Network Firewall firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatelessRuleGroups")]
    public IReadOnlyList<StatelessRuleGroup>? StatelessRuleGroups { get; init; }

    /// <summary>
    /// The actions to take on packets that don't match any of the stateless rule groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatelessDefaultActions")]
    public IReadOnlyList<string>? StatelessDefaultActions { get; init; }

    /// <summary>
    /// The actions to take on packet fragments that don't match any of the stateless rule groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatelessFragmentDefaultActions")]
    public IReadOnlyList<string>? StatelessFragmentDefaultActions { get; init; }

    /// <summary>
    /// Names of custom actions that are available for use in the stateless default actions settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatelessCustomActions")]
    public IReadOnlyList<string>? StatelessCustomActions { get; init; }

    /// <summary>
    /// The stateful rule groups that are used in the Network Firewall firewall policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatefulRuleGroups")]
    public IReadOnlyList<StatefulRuleGroup>? StatefulRuleGroups { get; init; }

    /// <summary>
    /// The default actions to take on a packet that doesn't match any stateful rules. The stateful default action is optional, and is only valid when using the strict rule order. Valid values of the stateful default action: aws:drop_strict aws:drop_established aws:alert_strict aws:alert_established
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatefulDefaultActions")]
    public IReadOnlyList<string>? StatefulDefaultActions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatefulEngineOptions")]
    public StatefulEngineOptions? StatefulEngineOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkFirewallPolicyDescription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StatelessRuleGroups.ValueEquals(other.StatelessRuleGroups)
            && StatelessDefaultActions.ValueEquals(other.StatelessDefaultActions)
            && StatelessFragmentDefaultActions.ValueEquals(other.StatelessFragmentDefaultActions)
            && StatelessCustomActions.ValueEquals(other.StatelessCustomActions)
            && StatefulRuleGroups.ValueEquals(other.StatefulRuleGroups)
            && StatefulDefaultActions.ValueEquals(other.StatefulDefaultActions)
            && StatefulEngineOptions.ValueEquals(other.StatefulEngineOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StatelessRuleGroups);
        hash.AddValue(StatelessDefaultActions);
        hash.AddValue(StatelessFragmentDefaultActions);
        hash.AddValue(StatelessCustomActions);
        hash.AddValue(StatefulRuleGroups);
        hash.AddValue(StatefulDefaultActions);
        hash.AddValue(StatefulEngineOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
