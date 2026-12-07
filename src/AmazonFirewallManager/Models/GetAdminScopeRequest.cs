using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record GetAdminScopeRequest
{
    /// <summary>
    /// The administrator account that you want to get the details for.
    /// </summary>
    [JsonPropertyName("AdminAccount")]
    public required string AdminAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
