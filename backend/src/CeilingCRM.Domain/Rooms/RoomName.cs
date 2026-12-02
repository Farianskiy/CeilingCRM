using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms;

public sealed record RoomName
{
    private const int MaxLength = 100;

    private RoomName(string value)
    {
        Value = value;
    }

    public string Value { get; }

    /// <summary>
    /// Создаёт название помещения.
    /// </summary>
    /// <param name="value">Название помещения в заказе.</param>
    /// <returns>Успешный результат с названием либо доменную ошибку.</returns>
    public static Result<RoomName, DomainError> Create(string value)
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

        return new RoomName(normalized);
    }

    /// <inheritdoc />
    public override string ToString() => Value;
}

