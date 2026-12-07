using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

/// <summary>
/// Describes an Amazon Web Services account's compliance with the Firewall Manager policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComplianceStatus>))]
public sealed class ComplianceStatus : OpenStringEnum<ComplianceStatus>
{
    private ComplianceStatus(string value) : base(value)
    {
    }

    public static readonly ComplianceStatus Compliant = new("COMPLIANT");

    public static readonly ComplianceStatus NonCompliant = new("NON_COMPLIANT");

    public TResult Match<TResult>(Func<TResult> onCompliant,
        Func<TResult> onNonCompliant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compliant => onCompliant(),
            _ when this == NonCompliant => onNonCompliant(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompliant, Action onNonCompliant, Action<string> otherwise)
    {
        if (this == Compliant) onCompliant();
        else if (this == NonCompliant) onNonCompliant();
        else otherwise(Value);
    }
}
