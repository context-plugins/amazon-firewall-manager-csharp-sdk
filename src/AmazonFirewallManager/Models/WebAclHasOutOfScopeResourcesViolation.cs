using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Extensions;
using AmazonFirewallManager.Core.Models;

namespace AmazonFirewallManager.Models;

public record WebAclHasOutOfScopeResourcesViolation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the web ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebACLArn")]
    public string? WebAclArn { get; init; }

    /// <summary>
    /// An array of Amazon Resource Name (ARN) for the resources that are out of scope of the policy and are associated with the web ACL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutOfScopeResourceList")]
    public IReadOnlyList<string>? OutOfScopeResourceList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebAclHasOutOfScopeResourcesViolation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WebAclArn.ValueEquals(other.WebAclArn)
            && OutOfScopeResourceList.ValueEquals(other.OutOfScopeResourceList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WebAclArn);
        hash.AddValue(OutOfScopeResourceList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
