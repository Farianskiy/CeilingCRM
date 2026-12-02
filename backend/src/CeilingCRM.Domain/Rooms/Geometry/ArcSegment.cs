using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed class ArcSegment : IContourSegment
{
    private const double FullCircle = Math.PI * 2d;
    private const double MaxApproximationStep = Math.PI / 36d;

    private ArcSegment(
        Point2D start,
        Point2D pointOnArc,
        Point2D end,
        Point2D center,
        decimal radiusMeters,
        double startAngle,
        double sweepRadians)
    {
        Start = start;
        PointOnArc = pointOnArc;
        End = end;
        Center = center;
        RadiusMeters = radiusMeters;
        StartAngle = startAngle;
        SweepRadians = sweepRadians;
        LengthMeters = Round(radiusMeters * (decimal)Math.Abs(sweepRadians));
        SignedAreaContribution = CalculateAreaContribution();
    }

    public Point2D Start { get; }

    public Point2D PointOnArc { get; }

    public Point2D End { get; }

    public Point2D Center { get; }

    public decimal RadiusMeters { get; }

    public decimal LengthMeters { get; }

    public decimal SignedAreaContribution { get; }

    public bool IsCurved => true;

    public double StartAngle { get; }

    public double SweepRadians { get; }

    /// <summary>
    /// Создаёт дугу окружности, проходящую через три последовательные точки.
    /// </summary>
    /// <param name="start">Начальная точка дуги.</param>
    /// <param name="pointOnArc">Контрольная точка на дуге.</param>
    /// <param name="end">Конечная точка дуги.</param>
    /// <returns>Успешный результат с дугой либо доменную ошибку.</returns>
    public static Result<ArcSegment, DomainError> Create(
        Point2D start,
        Point2D pointOnArc,
        Point2D end)
    {
        if (start is null || pointOnArc is null || end is null)
        {
            return GeneralErrors.ValueIsRequired("arcPoint");
        }

        if (start.IsNear(pointOnArc)
            || pointOnArc.IsNear(end)
            || start.IsNear(end))
        {
            return GeometryErrors.SegmentHasZeroLength();
        }

        var x1 = (double)start.X;
        var y1 = (double)start.Y;
        var x2 = (double)pointOnArc.X;
        var y2 = (double)pointOnArc.Y;
        var x3 = (double)end.X;
        var y3 = (double)end.Y;
        var determinant = 2d * ((x1 * (y2 - y3))
            + (x2 * (y3 - y1))
            + (x3 * (y1 - y2)));

        if (Math.Abs(determinant) < 0.000_000_1d)
        {
            return GeometryErrors.ArcPointsAreCollinear();
        }

        var squared1 = (x1 * x1) + (y1 * y1);
        var squared2 = (x2 * x2) + (y2 * y2);
        var squared3 = (x3 * x3) + (y3 * y3);
        var centerX = ((squared1 * (y2 - y3))
            + (squared2 * (y3 - y1))
            + (squared3 * (y1 - y2))) / determinant;
        var centerY = ((squared1 * (x3 - x2))
            + (squared2 * (x1 - x3))
            + (squared3 * (x2 - x1))) / determinant;
        var center = Point2D.FromCalculated(centerX, centerY);
        var radius = center.DistanceTo(start);
        var startAngle = Math.Atan2(y1 - centerY, x1 - centerX);
        var middleAngle = Math.Atan2(y2 - centerY, x2 - centerX);
        var endAngle = Math.Atan2(y3 - centerY, x3 - centerX);
        var counterClockwiseSweep = NormalizePositive(endAngle - startAngle);
        var counterClockwiseToMiddle = NormalizePositive(middleAngle - startAngle);
        var sweep = counterClockwiseToMiddle <= counterClockwiseSweep + 0.000_000_1d
            ? counterClockwiseSweep
            : counterClockwiseSweep - FullCircle;

        return new ArcSegment(
            start,
            pointOnArc,
            end,
            center,
            radius,
            startAngle,
            sweep);
    }

    /// <inheritdoc />
    public IReadOnlyList<Point2D> Approximate()
    {
        var stepCount = Math.Max(
            2,
            (int)Math.Ceiling(Math.Abs(SweepRadians) / MaxApproximationStep));
        var points = new List<Point2D>(stepCount + 1);

        for (var index = 0; index <= stepCount; index++)
        {
            var ratio = (double)index / stepCount;
            var angle = StartAngle + (SweepRadians * ratio);
            var x = (double)Center.X + ((double)RadiusMeters * Math.Cos(angle));
            var y = (double)Center.Y + ((double)RadiusMeters * Math.Sin(angle));
            points.Add(Point2D.FromCalculated(x, y));
        }

        points[0] = Start;
        points[^1] = End;
        return points;
    }

    private decimal CalculateAreaContribution()
    {
        var chordContribution = (Center.X * (End.Y - Start.Y))
            - (Center.Y * (End.X - Start.X));
        var sectorContribution = RadiusMeters
            * RadiusMeters
            * (decimal)SweepRadians;

        return Round((chordContribution + sectorContribution) / 2m);
    }

    private static double NormalizePositive(double angle)
    {
        var normalized = angle % FullCircle;
        return normalized < 0d ? normalized + FullCircle : normalized;
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 4, MidpointRounding.AwayFromZero);
}

