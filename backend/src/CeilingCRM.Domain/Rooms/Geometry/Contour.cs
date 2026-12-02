using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed class Contour
{
    private readonly IReadOnlyList<IContourSegment> _segments;
    private readonly IReadOnlyList<Point2D> _approximationPoints;

    private Contour(
        IReadOnlyList<IContourSegment> segments,
        IReadOnlyList<Point2D> approximationPoints)
    {
        _segments = segments;
        _approximationPoints = approximationPoints;
        SignedAreaSquareMeters = segments.Sum(segment => segment.SignedAreaContribution);
        AreaSquareMeters = Round(Math.Abs(SignedAreaSquareMeters));
        PerimeterMeters = Round(segments.Sum(segment => segment.LengthMeters));
        CurvedPerimeterMeters = Round(segments
            .Where(segment => segment.IsCurved)
            .Sum(segment => segment.LengthMeters));
    }

    public IReadOnlyCollection<IContourSegment> Segments => _segments;

    public decimal SignedAreaSquareMeters { get; }

    public decimal AreaSquareMeters { get; }

    public decimal PerimeterMeters { get; }

    public decimal CurvedPerimeterMeters { get; }

    public IReadOnlyList<Point2D> ApproximationPoints => _approximationPoints;

    /// <summary>
    /// Создаёт замкнутый контур из последовательно соединённых сегментов.
    /// </summary>
    /// <param name="segments">Прямые, дуги или ломаные сегменты контура.</param>
    /// <returns>Успешный результат с контуром либо доменную ошибку.</returns>
    public static Result<Contour, DomainError> Create(
        IReadOnlyCollection<IContourSegment> segments)
    {
        if (segments is null || segments.Count < 2)
        {
            return GeometryErrors.ContourHasTooFewSegments();
        }

        var segmentList = segments.ToArray();

        if (segmentList.Any(segment => segment is null))
        {
            return GeneralErrors.ValueIsInvalid(nameof(segments));
        }

        for (var index = 0; index < segmentList.Length; index++)
        {
            var current = segmentList[index];
            var next = segmentList[(index + 1) % segmentList.Length];

            if (!current.End.IsNear(next.Start))
            {
                return GeometryErrors.ContourIsNotClosed();
            }
        }

        var approximationPoints = BuildApproximation(segmentList);

        if (GeometryMath.HasSelfIntersections(approximationPoints))
        {
            return GeometryErrors.ContourSelfIntersects();
        }

        var contour = new Contour(segmentList, approximationPoints);

        if (contour.AreaSquareMeters <= 0.000_1m)
        {
            return GeometryErrors.ContourHasNoArea();
        }

        return contour;
    }

    /// <summary>
    /// Создаёт прямолинейный контур по трём или более вершинам.
    /// </summary>
    /// <param name="points">Вершины по часовой или против часовой стрелки.</param>
    /// <returns>Успешный результат с контуром либо доменную ошибку.</returns>
    public static Result<Contour, DomainError> CreatePolygon(
        IReadOnlyCollection<Point2D> points)
    {
        if (points is null || points.Count < 3)
        {
            return GeometryErrors.ContourHasTooFewSegments();
        }

        var pointList = points.ToArray();
        var segments = new List<IContourSegment>(pointList.Length);

        for (var index = 0; index < pointList.Length; index++)
        {
            var segmentResult = LineSegment.Create(
                pointList[index],
                pointList[(index + 1) % pointList.Length]);

            if (segmentResult.IsFailure)
            {
                return segmentResult.Error;
            }

            segments.Add(segmentResult.Value);
        }

        return Create(segments);
    }

    /// <summary>
    /// Создаёт прямоугольный контур от начала локальной системы координат.
    /// </summary>
    /// <param name="lengthMeters">Длина в метрах.</param>
    /// <param name="widthMeters">Ширина в метрах.</param>
    /// <returns>Успешный результат с контуром либо доменную ошибку.</returns>
    public static Result<Contour, DomainError> CreateRectangle(
        decimal lengthMeters,
        decimal widthMeters)
    {
        if (lengthMeters <= 0m)
        {
            return GeneralErrors.ValueMustBePositive(nameof(lengthMeters));
        }

        if (widthMeters <= 0m)
        {
            return GeneralErrors.ValueMustBePositive(nameof(widthMeters));
        }

        Point2D[] points =
        [
            Point2D.Create(0m, 0m).Value,
            Point2D.Create(lengthMeters, 0m).Value,
            Point2D.Create(lengthMeters, widthMeters).Value,
            Point2D.Create(0m, widthMeters).Value,
        ];

        return CreatePolygon(points);
    }

    /// <summary>
    /// Создаёт круглый внутренний или внешний контур из четырёх дуг.
    /// </summary>
    /// <param name="center">Центр окружности.</param>
    /// <param name="radiusMeters">Радиус в метрах.</param>
    /// <returns>Успешный результат с контуром либо доменную ошибку.</returns>
    public static Result<Contour, DomainError> CreateCircle(
        Point2D center,
        decimal radiusMeters)
    {
        if (center is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(center));
        }

        if (radiusMeters <= 0m)
        {
            return GeneralErrors.ValueMustBePositive(nameof(radiusMeters));
        }

        var radius = (double)radiusMeters;
        var centerX = (double)center.X;
        var centerY = (double)center.Y;
        var segments = new List<IContourSegment>(4);

        for (var quarter = 0; quarter < 4; quarter++)
        {
            var startAngle = quarter * Math.PI / 2d;
            var middleAngle = startAngle + (Math.PI / 4d);
            var endAngle = startAngle + (Math.PI / 2d);
            var arcResult = ArcSegment.Create(
                Point2D.FromCalculated(
                    centerX + (radius * Math.Cos(startAngle)),
                    centerY + (radius * Math.Sin(startAngle))),
                Point2D.FromCalculated(
                    centerX + (radius * Math.Cos(middleAngle)),
                    centerY + (radius * Math.Sin(middleAngle))),
                Point2D.FromCalculated(
                    centerX + (radius * Math.Cos(endAngle)),
                    centerY + (radius * Math.Sin(endAngle))));

            if (arcResult.IsFailure)
            {
                return arcResult.Error;
            }

            segments.Add(arcResult.Value);
        }

        return Create(segments);
    }

    private static IReadOnlyList<Point2D> BuildApproximation(
        IReadOnlyList<IContourSegment> segments)
    {
        var points = new List<Point2D>();

        foreach (var segment in segments)
        {
            var segmentPoints = segment.Approximate();

            if (points.Count == 0)
            {
                points.AddRange(segmentPoints);
                continue;
            }

            points.AddRange(segmentPoints.Skip(1));
        }

        if (!points[^1].IsNear(points[0]))
        {
            points.Add(points[0]);
        }

        return points;
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 3, MidpointRounding.AwayFromZero);
}

