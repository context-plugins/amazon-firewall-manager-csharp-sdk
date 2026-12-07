using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record FirewallSubnetIsOutOfScopeViolation
{
    /// <summary>
    /// The ID of the firewall subnet that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirewallSubnetId")]
    public string? FirewallSubnetId { get; init; }

    /// <summary>
    /// The VPC ID of the firewall subnet that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The Availability Zone of the firewall subnet that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZone")]
    public string? SubnetAvailabilityZone { get; init; }

    /// <summary>
    /// The Availability Zone ID of the firewall subnet that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetAvailabilityZoneId")]
    public string? SubnetAvailabilityZoneId { get; init; }

    /// <summary>
    /// The VPC endpoint ID of the firewall subnet that violates the policy scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcEndpointId")]
    public string? VpcEndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
