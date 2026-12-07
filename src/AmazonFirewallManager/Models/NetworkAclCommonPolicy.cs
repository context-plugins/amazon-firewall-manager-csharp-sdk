using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record NetworkAclCommonPolicy
{
    [JsonPropertyName("NetworkAclEntrySet")]
    public required NetworkAclEntrySet NetworkAclEntrySet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
