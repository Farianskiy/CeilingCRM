using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Application.Orders.Create;

public interface ICreateOrderHandler
{
    /// <summary>
    /// Создаёт заказ для активного замерщика.
    /// </summary>
    /// <param name="command">Контактные данные заказчика и владелец заказа.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Идентификатор заказа либо типизированную ошибку.</returns>
    Task<Result<Guid, DomainError>> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default);
}

