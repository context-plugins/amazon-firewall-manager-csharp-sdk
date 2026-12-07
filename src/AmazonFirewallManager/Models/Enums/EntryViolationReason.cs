using System;
using System.Text.Json.Serialization;
using AmazonFirewallManager.Core.Enum;

namespace AmazonFirewallManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EntryViolationReason>))]
public sealed class EntryViolationReason : OpenStringEnum<EntryViolationReason>
{
    private EntryViolationReason(string value) : base(value)
    {
    }

    public static readonly EntryViolationReason MissingExpectedEntry = new("MISSING_EXPECTED_ENTRY");

    public static readonly EntryViolationReason IncorrectEntryOrder = new("INCORRECT_ENTRY_ORDER");

    public static readonly EntryViolationReason EntryConflict = new("ENTRY_CONFLICT");

    public TResult Match<TResult>(Func<TResult> onMissingExpectedEntry,
        Func<TResult> onIncorrectEntryOrder,
        Func<TResult> onEntryConflict,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MissingExpectedEntry => onMissingExpectedEntry(),
            _ when this == IncorrectEntryOrder => onIncorrectEntryOrder(),
            _ when this == EntryConflict => onEntryConflict(),
            _ => otherwise(Value)
        };

    public void Match(Action onMissingExpectedEntry,
        Action onIncorrectEntryOrder,
        Action onEntryConflict,
        Action<string> otherwise)
    {
        if (this == MissingExpectedEntry) onMissingExpectedEntry();
        else if (this == IncorrectEntryOrder) onIncorrectEntryOrder();
        else if (this == EntryConflict) onEntryConflict();
        else otherwise(Value);
    }
}
