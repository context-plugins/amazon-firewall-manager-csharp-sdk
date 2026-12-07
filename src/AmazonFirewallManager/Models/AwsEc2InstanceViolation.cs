using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record AwsEc2InstanceViolation
{
    /// <summary>
    /// The resource ID of the EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ViolationTarget")]
    public string? ViolationTarget { get; init; }

    /// <summary>
    /// Violation detail for network interfaces associated with the EC2 instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwsEc2NetworkInterfaceViolations")]
    public IReadOnlyList<AwsEc2NetworkInterfaceViolation>? AwsEc2NetworkInterfaceViolations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AwsEc2InstanceViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ViolationTarget.ValueEquals(other.ViolationTarget)
            && AwsEc2NetworkInterfaceViolations.ValueEquals(other.AwsEc2NetworkInterfaceViolations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ViolationTarget);
        hash.AddValue(AwsEc2NetworkInterfaceViolations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
