using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ThirdPartyFirewallMissingExpectedRouteTableViolation
{
    /// <summary>
    /// The ID of the third-party firewall or VPC resource that's causing the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// The resource ID of the VPC associated with a fireawll subnet that's causing the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VPC")]
    public string? Vpc { get; init; }

    /// <summary>
    /// The Availability Zone of the firewall subnet that's causing the violation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The resource ID of the current route table that's associated with the subnet, if one is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentRouteTable")]
    public string? CurrentRouteTable { get; init; }

    /// <summary>
    /// The resource ID of the route table that should be associated with the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpectedRouteTable")]
    public string? ExpectedRouteTable { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
