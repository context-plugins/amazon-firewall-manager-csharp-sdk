using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;
using AmazonFirewallManager.Models.Enums;

namespace AmazonFirewallManager.Models;

public record PolicyTypeScope
{
    /// <summary>
    /// The list of policy types that the specified Firewall Manager administrator can manage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyTypes")]
    public IReadOnlyList<PolicyType>? PolicyTypes { get; init; }

    /// <summary>
    /// Allows the specified Firewall Manager administrator to manage all Firewall Manager policy types, except for third-party policy types. Third-party policy types can only be managed by the Firewall Manager default administrator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllPolicyTypesEnabled")]
    public bool? AllPolicyTypesEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolicyTypeScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyTypes.ValueEquals(other.PolicyTypes)
            && AllPolicyTypesEnabled.ValueEquals(other.AllPolicyTypesEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyTypes);
        hash.AddValue(AllPolicyTypesEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
