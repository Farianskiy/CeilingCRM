using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Orders;

public sealed record Address
{
    private const int MaxLength = 500;

    private Address(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт адрес заказа после нормализации и проверки значения.
    /// </summary>
    /// <param name="value">Адрес объекта заказчика.</param>
    /// <returns>Успешный результат с адресом либо доменную ошибку.</returns>
    public static Result<Address, DomainError> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return GeneralErrors.ValueIsRequired(nameof(value));
        }

        var normalized = value.Trim();

        if (normalized.Length > MaxLength)
        {
            return GeneralErrors.ValueIsTooLong(nameof(value), MaxLength);
        }

        return new Address(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

