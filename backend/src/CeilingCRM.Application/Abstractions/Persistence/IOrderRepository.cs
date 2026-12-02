using CeilingCRM.Domain.Orders;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    /// <summary>
    /// Ищет заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Заказ либо отсутствие значения.</returns>
    Task<Maybe<Order>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Добавляет новый заказ в хранилище.
    /// </summary>
    /// <param name="order">Созданный заказ.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    Task AddAsync(
        Order order,
        CancellationToken cancellationToken = default);
}

