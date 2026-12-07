using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record ViolationDetail
{
    /// <summary>
    /// The ID of the Firewall Manager policy that the violation details were requested for.
    /// </summary>
    [JsonPropertyName("PolicyId")]
    public required string PolicyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account that the violation details were requested for.
    /// </summary>
    [JsonPropertyName("MemberAccount")]
    public required string MemberAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resource ID that the violation details were requested for.
    /// </summary>
    [JsonPropertyName("ResourceId")]
    public required string ResourceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resource type that the violation details were requested for.
    /// </summary>
    [JsonPropertyName("ResourceType")]
    public required string ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of violations for the requested resource.
    /// </summary>
    [JsonPropertyName("ResourceViolations")]
    public required IReadOnlyList<ResourceViolation> ResourceViolations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ResourceTag objects associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTags")]
    public IReadOnlyList<Tag>? ResourceTags { get; init; }

    /// <summary>
    /// Brief description for the requested resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceDescription")]
    public string? ResourceDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ViolationDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyId.ValueEquals(other.PolicyId)
            && MemberAccount.ValueEquals(other.MemberAccount)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && ResourceViolations.ValueEquals(other.ResourceViolations)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && ResourceDescription.ValueEquals(other.ResourceDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyId);
        hash.AddValue(MemberAccount);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceViolations);
        hash.AddValue(ResourceTags);
        hash.AddValue(ResourceDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
