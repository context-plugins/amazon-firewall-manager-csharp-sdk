using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record BatchDisassociateResourceResponse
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
    /// The resources that failed to disassociate from the resource set.
    /// </summary>
    [JsonPropertyName("FailedItems")]
    public required IReadOnlyList<FailedItem> FailedItems
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDisassociateResourceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceSetIdentifier.ValueEquals(other.ResourceSetIdentifier)
            && FailedItems.ValueEquals(other.FailedItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceSetIdentifier);
        hash.AddValue(FailedItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
