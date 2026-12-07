using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PossibleRemediationAction
{
    /// <summary>
    /// A description of the list of remediation actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ordered list of remediation actions.
    /// </summary>
    [JsonPropertyName("OrderedRemediationActions")]
    public required IReadOnlyList<RemediationActionWithOrder> OrderedRemediationActions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about whether an action is taken by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsDefaultAction")]
    public bool? IsDefaultAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PossibleRemediationAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && OrderedRemediationActions.ValueEquals(other.OrderedRemediationActions)
            && IsDefaultAction.ValueEquals(other.IsDefaultAction)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(OrderedRemediationActions);
        hash.AddValue(IsDefaultAction);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
