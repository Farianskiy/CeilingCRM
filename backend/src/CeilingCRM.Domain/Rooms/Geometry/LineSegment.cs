using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed class LineSegment : IContourSegment
{
    private LineSegment(Point2D start, Point2D end)
    {
        Start = start;
        End = end;
        LengthMeters = start.DistanceTo(end);
        SignedAreaContribution = ((start.X * end.Y) - (end.X * start.Y)) / 2m;
    }

    public Point2D Start { get; }

    public Point2D End { get; }

    public decimal LengthMeters { get; }

    public decimal SignedAreaContribution { get; }

    public bool IsCurved => false;

    /// <summary>
    /// Создаёт прямой отрезок между двумя различными точками.
    /// </summary>
    /// <param name="start">Начальная точка.</param>
    /// <param name="end">Конечная точка.</param>
    /// <returns>Успешный результат с отрезком либо доменную ошибку.</returns>
    public static Result<LineSegment, DomainError> Create(Point2D start, Point2D end)
    {
        if (start is null || end is null)
        {
            return GeneralErrors.ValueIsRequired("segmentPoint");
        }

        if (start.IsNear(end))
        {
            return GeometryErrors.SegmentHasZeroLength();
        }

        return new LineSegment(start, end);
    }

    /// <inheritdoc />
    public IReadOnlyList<Point2D> Approximate() => [Start, End];
}

