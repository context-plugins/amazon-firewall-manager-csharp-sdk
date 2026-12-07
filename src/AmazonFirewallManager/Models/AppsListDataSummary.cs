using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record AppsListDataSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the applications list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListArn")]
    public string? ListArn { get; init; }

    /// <summary>
    /// The ID of the applications list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListId")]
    public string? ListId { get; init; }

    /// <summary>
    /// The name of the applications list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListName")]
    public string? ListName { get; init; }

    /// <summary>
    /// An array of App objects in the Firewall Manager applications list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppsList")]
    public IReadOnlyList<App>? AppsList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppsListDataSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListArn.ValueEquals(other.ListArn)
            && ListId.ValueEquals(other.ListId)
            && ListName.ValueEquals(other.ListName)
            && AppsList.ValueEquals(other.AppsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListArn);
        hash.AddValue(ListId);
        hash.AddValue(ListName);
        hash.AddValue(AppsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
