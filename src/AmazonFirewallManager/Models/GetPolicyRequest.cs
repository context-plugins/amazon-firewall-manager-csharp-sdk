using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record GetPolicyRequest
{
    /// <summary>
    /// The ID of the Firewall Manager policy that you want the details for.
    /// </summary>
    [JsonPropertyName("PolicyId")]
    public required string PolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
