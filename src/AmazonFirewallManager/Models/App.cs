using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record App
{
    /// <summary>
    /// The application's name.
    /// </summary>
    [JsonPropertyName("AppName")]
    public required string AppName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IP protocol name or number. The name can be one of tcp, udp, or icmp. For information on possible numbers, see Protocol Numbers.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required string Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The application's port number, for example 80.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
