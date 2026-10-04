using Baobab.SharedKernel.Domain.Primitives;
using Baobab.SharedKernel.Domain.Results;

namespace Baobab.SharedKernel.Domain.ValueObjects;

public sealed class PhoneNumber(string code, string value) : ValueObject
{
    public string Value { get; private set; } = value;
    public string CountryCode { get; private set; } = code;

    internal const int MaxLength = 50;
    internal const int MinLength = 6;
    internal const int CountryCodeMaxDigits = 3;

    public static Result Validate(string code, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result.Fail(Errors.PhoneNumberErrors.PhoneNumberNullOrEmpty);

        if (string.IsNullOrWhiteSpace(code))
            return Result.Fail(Errors.PhoneNumberErrors.PhoneNumberCountryCodeNullOrEmpty);

        if (value.Length < MinLength || value.Length > MaxLength)
            return Result.Fail(Errors.PhoneNumberErrors.PhoneNumberTooShortOrTooLong);

        if (value.Any(c => !char.IsAsciiDigit(c)))
            return Result.Fail(Errors.PhoneNumberErrors.PhoneNumberInvalid);

        // E.164 country calling code: 1-3 digits, not starting with 0, optionally prefixed with '+'
        var digits = StripPlus(code);
        if (digits.Length is 0 or > CountryCodeMaxDigits ||
            digits[0] == '0' ||
            digits.Any(c => !char.IsAsciiDigit(c)))
        {
            return Result.Fail(Errors.PhoneNumberErrors.PhoneNumberInvalidCountryCode);
        }

        return Result.Success();
    }

    /// <summary>
    /// Creates a phone number. The country code is normalised to the "+&lt;digits&gt;"
    /// form, so "233" and "+233" produce equal phone numbers.
    /// </summary>
    public static PhoneNumber Create(string code, string value)
        => new(NormalizeCountryCode(code), value);

    private static string NormalizeCountryCode(string code)
        => string.IsNullOrWhiteSpace(code) ? code : "+" + StripPlus(code);

    private static string StripPlus(string code)
    {
        var trimmed = code.Trim();
        return trimmed.StartsWith('+') ? trimmed[1..] : trimmed;
    }

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return CountryCode;
        yield return Value;
    }
}