using CeilingCRM.Domain.Common.Errors;

namespace CeilingCRM.Domain.Orders;

public static class OrderErrors
{
    /// <summary>
    /// Создаёт ошибку редактирования заказа в конечном статусе.
    /// </summary>
    /// <param name="status">Текущий статус заказа.</param>
    /// <returns>Доменная ошибка редактирования.</returns>
    public static DomainError IsNotEditable(OrderStatus status) => new(
        "order.not_editable",
        $"Order in status '{status}' cannot be edited.");

    /// <summary>
    /// Создаёт ошибку недопустимого перехода между статусами заказа.
    /// </summary>
    /// <param name="currentStatus">Текущий статус.</param>
    /// <param name="targetStatus">Запрошенный статус.</param>
    /// <returns>Доменная ошибка перехода статуса.</returns>
    public static DomainError InvalidStatusTransition(
        OrderStatus currentStatus,
        OrderStatus targetStatus) => new(
        "order.status.invalid_transition",
        $"Order cannot move from '{currentStatus}' to '{targetStatus}'.");

    /// <summary>
    /// Создаёт ошибку отмены заказа в конечном статусе.
    /// </summary>
    /// <param name="status">Текущий статус заказа.</param>
    /// <returns>Доменная ошибка отмены.</returns>
    public static DomainError CannotBeCancelled(OrderStatus status) => new(
        "order.cannot_be_cancelled",
        $"Order in status '{status}' cannot be cancelled.");

    /// <summary>
    /// Создаёт ошибку для времени изменения, предшествующего предыдущему изменению заказа.
    /// </summary>
    /// <returns>Доменная ошибка времени изменения.</returns>
    public static DomainError UpdateTimeIsInvalid() => new(
        "order.update_time.invalid",
        "Order update time cannot move backwards.");

    /// <summary>
    /// Создаёт ошибку изменения расчёта не в статусе черновика.
    /// </summary>
    /// <param name="status">Текущий статус заказа.</param>
    /// <returns>Доменная ошибка изменения расчёта.</returns>
    public static DomainError CalculationIsNotEditable(OrderStatus status) => new(
        "order.calculation.not_editable",
        $"Order calculation cannot be edited in status '{status}'.");

    /// <summary>
    /// Создаёт ошибку расчёта заказа без помещений.
    /// </summary>
    /// <returns>Доменная ошибка отсутствующих помещений.</returns>
    public static DomainError HasNoRooms() => new(
        "order.rooms.empty",
        "Order must contain at least one room before calculation is completed.");

    /// <summary>
    /// Создаёт ошибку расчёта заказа без товарных позиций.
    /// </summary>
    /// <returns>Доменная ошибка отсутствующих позиций.</returns>
    public static DomainError HasNoCalculationItems() => new(
        "order.calculation_items.empty",
        "Order must contain at least one calculation item before calculation is completed.");
}

