using CeilingCRM.Domain.Calculations;
using CeilingCRM.Domain.Common.Errors;
using CeilingCRM.Domain.Products;
using CeilingCRM.Domain.Rooms;
using CeilingCRM.Domain.Rooms.Geometry;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Orders;

public sealed class Order
{
    private const int MaxCommentLength = 2_000;
    private readonly List<Room> _rooms = [];

    private Order(
        Guid id,
        Guid measurerId,
        CustomerInfo customer,
        Address address,
        string? comment,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        MeasurerId = measurerId;
        Customer = customer;
        Address = address;
        Comment = comment;
        Discount = DiscountPercentage.Zero;
        Status = OrderStatus.Draft;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; }

    public Guid MeasurerId { get; }

    public CustomerInfo Customer { get; private set; }

    public Address Address { get; private set; }

    public OrderStatus Status { get; private set; }

    public DiscountPercentage Discount { get; private set; }

    public string? Comment { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public IReadOnlyCollection<Room> Rooms => _rooms.AsReadOnly();

    public Money Subtotal => Money.Sum(_rooms.Select(room => room.Total));

    public Money DiscountAmount => Subtotal.Multiply(Discount.Value / 100m);

    public Money Total => Subtotal.Subtract(DiscountAmount);

    /// <summary>
    /// Создаёт черновик заказа, принадлежащий указанному замерщику.
    /// </summary>
    /// <param name="measurerId">Идентификатор владельца-замерщика.</param>
    /// <param name="customerName">Имя заказчика.</param>
    /// <param name="customerPhone">Телефон заказчика.</param>
    /// <param name="address">Адрес объекта заказчика.</param>
    /// <param name="comment">Необязательный комментарий к заказу.</param>
    /// <param name="createdAtUtc">Дата и время создания в UTC.</param>
    /// <returns>Успешный результат с заказом либо первую ошибку проверки.</returns>
    public static Result<Order, DomainError> Create(
        Guid measurerId,
        string customerName,
        string customerPhone,
        string address,
        string? comment,
        DateTimeOffset createdAtUtc)
    {
        if (measurerId == Guid.Empty)
        {
            return GeneralErrors.ValueIsInvalid(nameof(measurerId));
        }

        var customerResult = CustomerInfo.Create(customerName, customerPhone);

        if (customerResult.IsFailure)
        {
            return customerResult.Error;
        }

        var addressResult = Address.Create(address);

        if (addressResult.IsFailure)
        {
            return addressResult.Error;
        }

        var commentResult = ValidateComment(comment);

        if (commentResult.IsFailure)
        {
            return commentResult.Error;
        }

        return new Order(
            Guid.CreateVersion7(),
            measurerId,
            customerResult.Value,
            addressResult.Value,
            NormalizeComment(comment),
            createdAtUtc);
    }

    /// <summary>
    /// Обновляет имя, телефон и адрес заказчика.
    /// </summary>
    /// <param name="customerName">Новое имя заказчика.</param>
    /// <param name="customerPhone">Новый телефон заказчика.</param>
    /// <param name="address">Новый адрес объекта.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> UpdateCustomer(
        string customerName,
        string customerPhone,
        string address,
        DateTimeOffset updatedAtUtc)
    {
        var editableResult = EnsureEditable();

        if (editableResult.IsFailure)
        {
            return editableResult.Error;
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        var customerResult = CustomerInfo.Create(customerName, customerPhone);

        if (customerResult.IsFailure)
        {
            return customerResult.Error;
        }

        var addressResult = Address.Create(address);

        if (addressResult.IsFailure)
        {
            return addressResult.Error;
        }

        Customer = customerResult.Value;
        Address = addressResult.Value;
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Изменяет или удаляет комментарий к заказу.
    /// </summary>
    /// <param name="comment">Новый комментарий; пустое значение удаляет комментарий.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> UpdateComment(
        string? comment,
        DateTimeOffset updatedAtUtc)
    {
        var editableResult = EnsureEditable();

        if (editableResult.IsFailure)
        {
            return editableResult.Error;
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        var commentResult = ValidateComment(comment);

        if (commentResult.IsFailure)
        {
            return commentResult.Error;
        }

        Comment = NormalizeComment(comment);
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Добавляет помещение с готовой геометрией в черновик заказа.
    /// </summary>
    /// <param name="name">Название помещения.</param>
    /// <param name="geometry">Внешний контур и внутренние вырезы потолка.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат с помещением либо доменную ошибку.</returns>
    public Result<Room, DomainError> AddRoom(
        string name,
        CeilingGeometry geometry,
        DateTimeOffset updatedAtUtc)
    {
        var draftResult = EnsureCalculationEditable();

        if (draftResult.IsFailure)
        {
            return draftResult.Error;
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        var roomResult = Room.Create(name, geometry);

        if (roomResult.IsFailure)
        {
            return roomResult.Error;
        }

        _rooms.Add(roomResult.Value);
        Touch(updatedAtUtc);

        return roomResult.Value;
    }

    /// <summary>
    /// Добавляет прямоугольное помещение в черновик заказа.
    /// </summary>
    /// <param name="name">Название помещения.</param>
    /// <param name="lengthMeters">Длина в метрах.</param>
    /// <param name="widthMeters">Ширина в метрах.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат с помещением либо доменную ошибку.</returns>
    public Result<Room, DomainError> AddRectangleRoom(
        string name,
        decimal lengthMeters,
        decimal widthMeters,
        DateTimeOffset updatedAtUtc)
    {
        var geometryResult = CeilingGeometry.CreateRectangle(lengthMeters, widthMeters);

        return geometryResult.IsFailure
            ? geometryResult.Error
            : AddRoom(name, geometryResult.Value, updatedAtUtc);
    }

    /// <summary>
    /// Заменяет геометрию помещения и пересчитывает его площадь и периметры.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <param name="geometry">Новая геометрия потолка.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> UpdateRoomGeometry(
        Guid roomId,
        CeilingGeometry geometry,
        DateTimeOffset updatedAtUtc)
    {
        var validationResult = ValidateCalculationChange(roomId, updatedAtUtc);

        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        var room = FindRoom(roomId);
        var updateResult = room!.UpdateGeometry(geometry);

        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        Touch(updatedAtUtc);
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Удаляет помещение вместе с его позициями расчёта.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> RemoveRoom(Guid roomId, DateTimeOffset updatedAtUtc)
    {
        var validationResult = ValidateCalculationChange(roomId, updatedAtUtc);

        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        _rooms.Remove(FindRoom(roomId)!);
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Добавляет товар или работу из каталога в расчёт помещения.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <param name="product">Активная позиция каталога.</param>
    /// <param name="quantity">Количество товара или работы.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат с позицией расчёта либо доменную ошибку.</returns>
    public Result<CalculationItem, DomainError> AddProduct(
        Guid roomId,
        Product product,
        decimal quantity,
        DateTimeOffset updatedAtUtc)
    {
        var validationResult = ValidateCalculationChange(roomId, updatedAtUtc);

        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        var itemResult = FindRoom(roomId)!.AddProduct(product, quantity);

        if (itemResult.IsFailure)
        {
            return itemResult.Error;
        }

        Touch(updatedAtUtc);
        return itemResult.Value;
    }

    /// <summary>
    /// Изменяет количество в позиции расчёта помещения.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <param name="itemId">Идентификатор позиции расчёта.</param>
    /// <param name="quantity">Новое количество.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> UpdateProductQuantity(
        Guid roomId,
        Guid itemId,
        decimal quantity,
        DateTimeOffset updatedAtUtc)
    {
        var validationResult = ValidateCalculationChange(roomId, updatedAtUtc);

        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        var updateResult = FindRoom(roomId)!.UpdateProductQuantity(itemId, quantity);

        if (updateResult.IsFailure)
        {
            return updateResult.Error;
        }

        Touch(updatedAtUtc);
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Удаляет позицию из расчёта помещения.
    /// </summary>
    /// <param name="roomId">Идентификатор помещения.</param>
    /// <param name="itemId">Идентификатор позиции расчёта.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> RemoveCalculationItem(
        Guid roomId,
        Guid itemId,
        DateTimeOffset updatedAtUtc)
    {
        var validationResult = ValidateCalculationChange(roomId, updatedAtUtc);

        if (validationResult.IsFailure)
        {
            return validationResult.Error;
        }

        var removeResult = FindRoom(roomId)!.RemoveCalculationItem(itemId);

        if (removeResult.IsFailure)
        {
            return removeResult.Error;
        }

        Touch(updatedAtUtc);
        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Устанавливает ручную процентную скидку на весь заказ.
    /// </summary>
    /// <param name="percentage">Скидка от 0 до 100 процентов.</param>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо доменную ошибку.</returns>
    public UnitResult<DomainError> SetDiscount(
        decimal percentage,
        DateTimeOffset updatedAtUtc)
    {
        var draftResult = EnsureCalculationEditable();

        if (draftResult.IsFailure)
        {
            return draftResult.Error;
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        var discountResult = DiscountPercentage.Create(percentage);

        if (discountResult.IsFailure)
        {
            return discountResult.Error;
        }

        Discount = discountResult.Value;
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    /// <summary>
    /// Завершает расчёт черновика заказа.
    /// </summary>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо ошибку состава или перехода статуса.</returns>
    public UnitResult<DomainError> MarkCalculated(DateTimeOffset updatedAtUtc)
    {
        if (_rooms.Count == 0)
        {
            return OrderErrors.HasNoRooms();
        }

        if (_rooms.All(room => room.CalculationItems.Count == 0))
        {
            return OrderErrors.HasNoCalculationItems();
        }

        return ChangeStatus(OrderStatus.Draft, OrderStatus.Calculated, updatedAtUtc);
    }

    /// <summary>
    /// Помечает рассчитанный заказ как согласованный заказчиком.
    /// </summary>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо ошибку перехода статуса.</returns>
    public UnitResult<DomainError> Approve(DateTimeOffset updatedAtUtc) =>
        ChangeStatus(OrderStatus.Calculated, OrderStatus.Approved, updatedAtUtc);

    /// <summary>
    /// Переводит согласованный заказ в работу.
    /// </summary>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо ошибку перехода статуса.</returns>
    public UnitResult<DomainError> StartWork(DateTimeOffset updatedAtUtc) =>
        ChangeStatus(OrderStatus.Approved, OrderStatus.InProgress, updatedAtUtc);

    /// <summary>
    /// Завершает заказ, находящийся в работе.
    /// </summary>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо ошибку перехода статуса.</returns>
    public UnitResult<DomainError> Complete(DateTimeOffset updatedAtUtc) =>
        ChangeStatus(OrderStatus.InProgress, OrderStatus.Completed, updatedAtUtc);

    /// <summary>
    /// Отменяет незавершённый заказ.
    /// </summary>
    /// <param name="updatedAtUtc">Дата и время изменения в UTC.</param>
    /// <returns>Успешный результат либо ошибку, если заказ уже завершён или отменён.</returns>
    public UnitResult<DomainError> Cancel(DateTimeOffset updatedAtUtc)
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            return OrderErrors.CannotBeCancelled(Status);
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        Status = OrderStatus.Cancelled;
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    private static UnitResult<DomainError> ValidateComment(string? comment)
    {
        if (comment?.Trim().Length > MaxCommentLength)
        {
            return GeneralErrors.ValueIsTooLong(nameof(comment), MaxCommentLength);
        }

        return UnitResult.Success<DomainError>();
    }

    private static string? NormalizeComment(string? comment) =>
        string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

    private UnitResult<DomainError> ValidateCalculationChange(
        Guid roomId,
        DateTimeOffset updatedAtUtc)
    {
        var draftResult = EnsureCalculationEditable();

        if (draftResult.IsFailure)
        {
            return draftResult.Error;
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        return FindRoom(roomId) is null
            ? RoomErrors.NotFound(roomId)
            : UnitResult.Success<DomainError>();
    }

    private UnitResult<DomainError> ChangeStatus(
        OrderStatus expectedStatus,
        OrderStatus newStatus,
        DateTimeOffset updatedAtUtc)
    {
        if (Status != expectedStatus)
        {
            return OrderErrors.InvalidStatusTransition(Status, newStatus);
        }

        var timeResult = ValidateUpdateTime(updatedAtUtc);

        if (timeResult.IsFailure)
        {
            return timeResult.Error;
        }

        Status = newStatus;
        Touch(updatedAtUtc);

        return UnitResult.Success<DomainError>();
    }

    private UnitResult<DomainError> EnsureEditable()
    {
        if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
        {
            return OrderErrors.IsNotEditable(Status);
        }

        return UnitResult.Success<DomainError>();
    }

    private UnitResult<DomainError> EnsureCalculationEditable() =>
        Status == OrderStatus.Draft
            ? UnitResult.Success<DomainError>()
            : OrderErrors.CalculationIsNotEditable(Status);

    private UnitResult<DomainError> ValidateUpdateTime(DateTimeOffset updatedAtUtc)
    {
        if (updatedAtUtc < UpdatedAtUtc)
        {
            return OrderErrors.UpdateTimeIsInvalid();
        }

        return UnitResult.Success<DomainError>();
    }

    private Room? FindRoom(Guid roomId) =>
        _rooms.FirstOrDefault(room => room.Id == roomId);

    private void Touch(DateTimeOffset updatedAtUtc) => UpdatedAtUtc = updatedAtUtc;
}

