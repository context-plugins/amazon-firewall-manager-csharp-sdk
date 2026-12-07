using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ProtocolsListDataSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the specified protocols list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListArn")]
    public string? ListArn { get; init; }

    /// <summary>
    /// The ID of the specified protocols list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListId")]
    public string? ListId { get; init; }

    /// <summary>
    /// The name of the specified protocols list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListName")]
    public string? ListName { get; init; }

    /// <summary>
    /// An array of protocols in the Firewall Manager protocols list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProtocolsList")]
    public IReadOnlyList<string>? ProtocolsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtocolsListDataSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListArn.ValueEquals(other.ListArn)
            && ListId.ValueEquals(other.ListId)
            && ListName.ValueEquals(other.ListName)
            && ProtocolsList.ValueEquals(other.ProtocolsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListArn);
        hash.AddValue(ListId);
        hash.AddValue(ListName);
        hash.AddValue(ProtocolsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
