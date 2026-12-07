using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Indicates whether the policy is in or out of an admin's policy or Region scope. ACTIVE - The administrator can manage and delete the policy. OUT_OF_ADMIN_SCOPE - The administrator can view the policy, but they can't edit or delete the policy. Existing policy protections stay in place. Any new resources that come into scope of the policy won't be protected.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyStatus>))]
public sealed class PolicyStatus : OpenStringEnum<PolicyStatus>
{
    private PolicyStatus(string value) : base(value)
    {
    }

    public static readonly PolicyStatus Active = new("ACTIVE");

    public static readonly PolicyStatus OutOfAdminScope = new("OUT_OF_ADMIN_SCOPE");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onOutOfAdminScope,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == OutOfAdminScope => onOutOfAdminScope(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onOutOfAdminScope, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == OutOfAdminScope) onOutOfAdminScope();
        else otherwise(Value);
    }
}
