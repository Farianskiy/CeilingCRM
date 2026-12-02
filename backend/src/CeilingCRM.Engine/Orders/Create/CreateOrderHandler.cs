using CeilingCRM.Application.Abstractions.Persistence;
using CeilingCRM.Application.Abstractions.Time;
using CeilingCRM.Application.Measurers;
using CeilingCRM.Application.Orders.Create;
using CeilingCRM.Domain.Common.Errors;
using CeilingCRM.Domain.Orders;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Engine.Orders.Create;

public sealed class CreateOrderHandler(
    IMeasurerRepository measurerRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider) : ICreateOrderHandler
{
    /// <inheritdoc />
    public async Task<Result<Guid, DomainError>> HandleAsync(
        CreateOrderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(command));
        }

        if (command.MeasurerId == Guid.Empty)
        {
            return GeneralErrors.ValueIsInvalid(nameof(command.MeasurerId));
        }

        var measurerMaybe = await measurerRepository.GetByIdAsync(
            command.MeasurerId,
            cancellationToken);

        if (measurerMaybe.HasNoValue)
        {
            return MeasurerErrors.NotFound(command.MeasurerId);
        }

        var measurer = measurerMaybe.Value;

        if (!measurer.IsActive)
        {
            return MeasurerErrors.IsInactive(measurer.Id);
        }

        var orderResult = Order.Create(
            measurer.Id,
            command.CustomerName,
            command.CustomerPhone,
            command.Address,
            command.Comment,
            dateTimeProvider.UtcNow);

        if (orderResult.IsFailure)
        {
            return orderResult.Error;
        }

        await orderRepository.AddAsync(orderResult.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return orderResult.Value.Id;
    }
}

