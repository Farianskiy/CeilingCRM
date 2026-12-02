namespace CeilingCRM.Application.Orders.Create;

public sealed record CreateOrderCommand(
    Guid MeasurerId,
    string CustomerName,
    string CustomerPhone,
    string Address,
    string? Comment);

