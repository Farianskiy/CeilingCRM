using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Orders;

public sealed record PhoneNumber
{
    private const int MinDigits = 10;
    private const int MaxDigits = 15;

    private PhoneNumber(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт нормализованный телефон заказчика.
    /// </summary>
    /// <param name="value">Телефон, содержащий от 10 до 15 цифр.</param>
    /// <returns>Успешный результат с телефоном либо доменную ошибку.</returns>
    public static Result<PhoneNumber, DomainError> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return GeneralErrors.ValueIsRequired(nameof(value));
        }

        var trimmed = value.Trim();
        var hasLeadingPlus = trimmed[0] == '+';
        var digits = new string(trimmed.Where(char.IsAsciiDigit).ToArray());

        if (digits.Length is < MinDigits or > MaxDigits)
        {
            return GeneralErrors.ValueIsInvalid(nameof(value));
        }

        var unsupportedCharacters = trimmed
            .Skip(hasLeadingPlus ? 1 : 0)
            .Any(character => !char.IsAsciiDigit(character)
                && character is not ' '
                && character is not '-'
                && character is not '('
                && character is not ')');

        if (unsupportedCharacters)
        {
            return GeneralErrors.ValueIsInvalid(nameof(value));
        }

        return new PhoneNumber(hasLeadingPlus ? $"+{digits}" : digits);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

