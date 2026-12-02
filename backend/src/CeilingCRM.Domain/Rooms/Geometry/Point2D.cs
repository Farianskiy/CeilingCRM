using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed record Point2D
{
    private Point2D(decimal x, decimal y)
    {
        X = Round(x);
        Y = Round(y);
    }

    public decimal X { get; }

    public decimal Y { get; }

    /// <summary>
    /// Создаёт точку в локальной системе координат помещения.
    /// </summary>
    /// <param name="x">Координата X в метрах.</param>
    /// <param name="y">Координата Y в метрах.</param>
    /// <returns>Успешный результат с точкой.</returns>
    public static Result<Point2D, DomainError> Create(decimal x, decimal y) =>
        new Point2D(x, y);

    /// <summary>
    /// Вычисляет расстояние до другой точки.
    /// </summary>
    /// <param name="other">Конечная точка.</param>
    /// <returns>Расстояние в метрах.</returns>
    public decimal DistanceTo(Point2D other)
    {
        var deltaX = (double)(other.X - X);
        var deltaY = (double)(other.Y - Y);

        return Round((decimal)Math.Sqrt((deltaX * deltaX) + (deltaY * deltaY)));
    }

    internal bool IsNear(Point2D other, decimal tolerance = 0.000_1m) =>
        Math.Abs(X - other.X) <= tolerance
        && Math.Abs(Y - other.Y) <= tolerance;

    internal static Point2D FromCalculated(double x, double y) =>
        new((decimal)x, (decimal)y);

    private static decimal Round(decimal value) =>
        Math.Round(value, 4, MidpointRounding.AwayFromZero);
}

