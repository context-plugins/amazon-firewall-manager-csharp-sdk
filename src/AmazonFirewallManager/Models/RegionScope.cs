using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record RegionScope
{
    /// <summary>
    /// The Amazon Web Services Regions that the specified Firewall Manager administrator can perform actions in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Regions")]
    public IReadOnlyList<string>? Regions { get; init; }

    /// <summary>
    /// Allows the specified Firewall Manager administrator to manage all Amazon Web Services Regions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllRegionsEnabled")]
    public bool? AllRegionsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegionScope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Regions.ValueEquals(other.Regions)
            && AllRegionsEnabled.ValueEquals(other.AllRegionsEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Regions);
        hash.AddValue(AllRegionsEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
