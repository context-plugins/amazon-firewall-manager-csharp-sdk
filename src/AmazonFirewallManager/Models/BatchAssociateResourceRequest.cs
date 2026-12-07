using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record BatchAssociateResourceRequest
{
    /// <summary>
    /// A unique identifier for the resource set, used in a request to refer to the resource set.
    /// </summary>
    [JsonPropertyName("ResourceSetIdentifier")]
    public required string ResourceSetIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The uniform resource identifiers (URIs) of resources that should be associated to the resource set. The URIs must be Amazon Resource Names (ARNs).
    /// </summary>
    [JsonPropertyName("Items")]
    public required IReadOnlyList<string> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchAssociateResourceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceSetIdentifier.ValueEquals(other.ResourceSetIdentifier)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceSetIdentifier);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
