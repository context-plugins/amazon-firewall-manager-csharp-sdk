using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record GetProtocolsListRequest
{
    /// <summary>
    /// The ID of the Firewall Manager protocols list that you want the details for.
    /// </summary>
    [JsonPropertyName("ListId")]
    public required string ListId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the list to retrieve is a default list owned by Firewall Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultList")]
    public bool? DefaultList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
