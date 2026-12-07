using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ProtocolsListData
{
    /// <summary>
    /// The ID of the Firewall Manager protocols list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListId")]
    public string? ListId { get; init; }

    /// <summary>
    /// The name of the Firewall Manager protocols list.
    /// </summary>
    [JsonPropertyName("ListName")]
    public required string ListName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for each update to the list. When you update the list, the update token must match the token of the current version of the application list. You can retrieve the update token by getting the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ListUpdateToken")]
    public string? ListUpdateToken { get; init; }

    /// <summary>
    /// The time that the Firewall Manager protocols list was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The time that the Firewall Manager protocols list was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>
    /// An array of protocols in the Firewall Manager protocols list.
    /// </summary>
    [JsonPropertyName("ProtocolsList")]
    public required IReadOnlyList<string> ProtocolsList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of previous version numbers to their corresponding protocol arrays.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousProtocolsList")]
    public IReadOnlyDictionary<string, JsonElement>? PreviousProtocolsList
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProtocolsListData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ListId.ValueEquals(other.ListId)
            && ListName.ValueEquals(other.ListName)
            && ListUpdateToken.ValueEquals(other.ListUpdateToken)
            && CreateTime.ValueEquals(other.CreateTime)
            && LastUpdateTime.ValueEquals(other.LastUpdateTime)
            && ProtocolsList.ValueEquals(other.ProtocolsList)
            && PreviousProtocolsList.ValueEquals(other.PreviousProtocolsList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ListId);
        hash.AddValue(ListName);
        hash.AddValue(ListUpdateToken);
        hash.AddValue(CreateTime);
        hash.AddValue(LastUpdateTime);
        hash.AddValue(ProtocolsList);
        hash.AddValue(PreviousProtocolsList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
