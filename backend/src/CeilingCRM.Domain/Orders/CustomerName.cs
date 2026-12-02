using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Orders;

public sealed record CustomerName
{
    private const int MaxLength = 200;

    private CustomerName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт имя заказчика после нормализации и проверки значения.
    /// </summary>
    /// <param name="value">Имя заказчика.</param>
    /// <returns>Успешный результат с именем либо доменную ошибку.</returns>
    public static Result<CustomerName, DomainError> Create(string value)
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

        return new CustomerName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

