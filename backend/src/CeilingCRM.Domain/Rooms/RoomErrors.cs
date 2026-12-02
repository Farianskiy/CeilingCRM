using CeilingCRM.Domain.Common.Errors;

namespace CeilingCRM.Domain.Rooms;

public static class RoomErrors
{
    /// <summary>
    /// Создаёт ошибку отсутствующего помещения.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <returns>Доменная ошибка отсутствующего помещения.</returns>
    public static DomainError NotFound(Guid roomId) => new(
        "room.not_found",
        $"Room '{roomId}' was not found in the order.");

    /// <summary>
    /// Создаёт ошибку отсутствующей позиции расчёта.
    /// </summary>
    /// <param name="itemId">Идентификатор позиции расчёта.</param>
    /// <returns>Доменная ошибка отсутствующей позиции.</returns>
    public static DomainError CalculationItemNotFound(Guid itemId) => new(
        "room.calculation_item.not_found",
        $"Calculation item '{itemId}' was not found in the room.");
}

