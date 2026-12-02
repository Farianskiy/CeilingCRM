using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed class PolylineSegment : IContourSegment
{
    private readonly IReadOnlyList<Point2D> _points;

    private PolylineSegment(IReadOnlyList<Point2D> points)
    {
        _points = points;
        Start = points[0];
        End = points[^1];
        LengthMeters = CalculateLength(points);
        SignedAreaContribution = CalculateAreaContribution(points);
    }

    public Point2D Start { get; }

    public Point2D End { get; }

    public decimal LengthMeters { get; }

    public decimal SignedAreaContribution { get; }

    public bool IsCurved => true;

    public IReadOnlyList<Point2D> Points => _points;

    /// <summary>
    /// Создаёт приближение произвольной кривой по контрольным точкам.
    /// </summary>
    /// <param name="points">Минимум две последовательные контрольные точки.</param>
    /// <returns>Успешный результат с ломаной либо доменную ошибку.</returns>
    public static Result<PolylineSegment, DomainError> Create(
        IReadOnlyCollection<Point2D> points)
    {
        if (points is null || points.Count < 2)
        {
            return GeneralErrors.ValueIsInvalid(nameof(points));
        }

        var pointList = points.ToArray();

        if (pointList.Any(point => point is null))
        {
            return GeneralErrors.ValueIsInvalid(nameof(points));
        }

        for (var index = 0; index < pointList.Length - 1; index++)
        {
            if (pointList[index].IsNear(pointList[index + 1]))
            {
                return GeometryErrors.SegmentHasZeroLength();
            }
        }

        return new PolylineSegment(pointList);
    }

    /// <inheritdoc />
    public IReadOnlyList<Point2D> Approximate() => _points;

    private static decimal CalculateLength(IReadOnlyList<Point2D> points)
    {
        var length = 0m;

        for (var index = 0; index < points.Count - 1; index++)
        {
            length += points[index].DistanceTo(points[index + 1]);
        }

        return length;
    }

    private static decimal CalculateAreaContribution(IReadOnlyList<Point2D> points)
    {
        var contribution = 0m;

        for (var index = 0; index < points.Count - 1; index++)
        {
            contribution += ((points[index].X * points[index + 1].Y)
                - (points[index + 1].X * points[index].Y)) / 2m;
        }

        return contribution;
    }
}

