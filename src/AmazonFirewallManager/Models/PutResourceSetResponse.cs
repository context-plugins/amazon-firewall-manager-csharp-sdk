using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record PutResourceSetResponse
{
    [JsonPropertyName("ResourceSet")]
    public required ResourceSet ResourceSet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource set.
    /// </summary>
    [JsonPropertyName("ResourceSetArn")]
    public required string ResourceSetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
