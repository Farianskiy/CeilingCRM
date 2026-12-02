using CeilingCRM.Domain.Calculations;
using CeilingCRM.Domain.Common.Errors;
using CeilingCRM.Domain.Products;
using CeilingCRM.Domain.Rooms.Geometry;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms;

public sealed class Room
{
    private readonly List<CalculationItem> _calculationItems = [];

    private Room(Guid id, RoomName name, CeilingGeometry geometry)
    {
        Id = id;
        Name = name;
        Geometry = geometry;
    }

    public Guid Id { get; }

    public RoomName Name { get; private set; }

    public CeilingGeometry Geometry { get; private set; }

    public decimal AreaSquareMeters => Geometry.AreaSquareMeters;

    public decimal OuterPerimeterMeters => Geometry.OuterPerimeterMeters;

    public decimal InnerPerimeterMeters => Geometry.InnerPerimeterMeters;

    public decimal CurvedPerimeterMeters => Geometry.CurvedPerimeterMeters;

    public IReadOnlyCollection<CalculationItem> CalculationItems =>
        _calculationItems.AsReadOnly();

    public Money Total => Money.Sum(_calculationItems.Select(item => item.Total));

    /// <summary>
    /// Создаёт помещение с заранее построенной геометрией потолка.
    /// </summary>
    /// <param name="name">Название помещения.</param>
    /// <param name="geometry">Внешний контур и внутренние вырезы потолка.</param>
    /// <returns>Успешный результат с помещением либо доменную ошибку.</returns>
    public static Result<Room, DomainError> Create(
        string name,
        CeilingGeometry geometry)
    {
        var nameResult = RoomName.Create(name);

        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        if (geometry is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(geometry));
        }

        return new Room(Guid.CreateVersion7(), nameResult.Value, geometry);
    }

    /// <summary>
    /// Создаёт прямоугольное помещение по длине и ширине.
    /// </summary>
    /// <param name="name">Название помещения.</param>
    /// <param name="lengthMeters">Длина в метрах.</param>
    /// <param name="widthMeters">Ширина в метрах.</param>
    /// <returns>Успешный результат с помещением либо доменную ошибку.</returns>
    public static Result<Room, DomainError> CreateRectangle(
        string name,
        decimal lengthMeters,
        decimal widthMeters)
    {
        var geometryResult = CeilingGeometry.CreateRectangle(lengthMeters, widthMeters);

        return geometryResult.IsFailure
            ? geometryResult.Error
            : Create(name, geometryResult.Value);
    }

    internal UnitResult<DomainError> UpdateGeometry(CeilingGeometry geometry)
    {
        if (geometry is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(geometry));
        }

        Geometry = geometry;
        return UnitResult.Success<DomainError>();
    }

    internal Result<CalculationItem, DomainError> AddProduct(
        Product product,
        decimal quantity)
    {
        var itemResult = CalculationItem.Create(product, quantity);

        if (itemResult.IsFailure)
        {
            return itemResult.Error;
        }

        _calculationItems.Add(itemResult.Value);
        return itemResult.Value;
    }

    internal UnitResult<DomainError> UpdateProductQuantity(Guid itemId, decimal quantity)
    {
        var item = _calculationItems.FirstOrDefault(item => item.Id == itemId);

        if (item is null)
        {
            return RoomErrors.CalculationItemNotFound(itemId);
        }

        return item.ChangeQuantity(quantity);
    }

    internal UnitResult<DomainError> RemoveCalculationItem(Guid itemId)
    {
        var item = _calculationItems.FirstOrDefault(item => item.Id == itemId);

        if (item is null)
        {
            return RoomErrors.CalculationItemNotFound(itemId);
        }

        _calculationItems.Remove(item);
        return UnitResult.Success<DomainError>();
    }
}

