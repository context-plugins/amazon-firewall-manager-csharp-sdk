using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record FirewallSubnetMissingVpcEndpointViolation
{
    /// <summary>
    /// The ID of the firewall that this VPC endpoint is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetId")]
    public string? FirewallSubnetId { get; init; }

    /// <summary>
    /// The resource ID of the VPC associated with the deleted VPC subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The name of the Availability Zone of the deleted VPC subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public string? SubnetAvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone of the deleted VPC subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZoneId")]
    public string? SubnetAvailabilityZoneId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
