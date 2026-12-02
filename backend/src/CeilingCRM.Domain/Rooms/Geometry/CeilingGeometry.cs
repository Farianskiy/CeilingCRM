using CeilingCRM.Domain.Common.Errors;
using CSharpFunctionalExtensions;

namespace CeilingCRM.Domain.Rooms.Geometry;

public sealed class CeilingGeometry
{
    private readonly IReadOnlyList<Contour> _innerContours;

    private CeilingGeometry(Contour outerContour, IReadOnlyList<Contour> innerContours)
    {
        OuterContour = outerContour;
        _innerContours = innerContours;
        AreaSquareMeters = Round(
            outerContour.AreaSquareMeters
            - innerContours.Sum(contour => contour.AreaSquareMeters));
        OuterPerimeterMeters = outerContour.PerimeterMeters;
        InnerPerimeterMeters = Round(innerContours.Sum(contour => contour.PerimeterMeters));
        CurvedPerimeterMeters = Round(
            outerContour.CurvedPerimeterMeters
            + innerContours.Sum(contour => contour.CurvedPerimeterMeters));
    }

    public Contour OuterContour { get; }

    public IReadOnlyCollection<Contour> InnerContours => _innerContours;

    public decimal AreaSquareMeters { get; }

    public decimal OuterPerimeterMeters { get; }

    public decimal InnerPerimeterMeters { get; }

    public decimal CurvedPerimeterMeters { get; }

    /// <summary>
    /// Создаёт геометрию потолка из внешнего контура и внутренних вырезов.
    /// </summary>
    /// <param name="outerContour">Внешний контур помещения.</param>
    /// <param name="innerContours">Колонны и другие внутренние вырезы.</param>
    /// <returns>Успешный результат с геометрией либо доменную ошибку.</returns>
    public static Result<CeilingGeometry, DomainError> Create(
        Contour outerContour,
        IReadOnlyCollection<Contour>? innerContours = null)
    {
        if (outerContour is null)
        {
            return GeneralErrors.ValueIsRequired(nameof(outerContour));
        }

        var innerContourList = innerContours?.ToArray() ?? [];

        if (innerContourList.Any(contour => contour is null))
        {
            return GeneralErrors.ValueIsInvalid(nameof(innerContours));
        }

        for (var index = 0; index < innerContourList.Length; index++)
        {
            var inner = innerContourList[index];

            if (!GeometryMath.IsPointInsideContour(
                    inner.ApproximationPoints[0],
                    outerContour.ApproximationPoints)
                || GeometryMath.ContoursIntersect(
                    outerContour.ApproximationPoints,
                    inner.ApproximationPoints))
            {
                return GeometryErrors.InnerContourIsOutside();
            }

            for (var otherIndex = index + 1;
                otherIndex < innerContourList.Length;
                otherIndex++)
            {
                var other = innerContourList[otherIndex];
                var contoursIntersect = GeometryMath.ContoursIntersect(
                    inner.ApproximationPoints,
                    other.ApproximationPoints);
                var oneContainsOther = GeometryMath.IsPointInsideContour(
                        inner.ApproximationPoints[0],
                        other.ApproximationPoints)
                    || GeometryMath.IsPointInsideContour(
                        other.ApproximationPoints[0],
                        inner.ApproximationPoints);

                if (contoursIntersect || oneContainsOther)
                {
                    return GeometryErrors.InnerContoursIntersect();
                }
            }
        }

        var geometry = new CeilingGeometry(outerContour, innerContourList);

        if (geometry.AreaSquareMeters <= 0m)
        {
            return GeometryErrors.ResultingAreaIsInvalid();
        }

        return geometry;
    }

    /// <summary>
    /// Создаёт геометрию прямоугольного помещения без внутренних вырезов.
    /// </summary>
    /// <param name="lengthMeters">Длина помещения.</param>
    /// <param name="widthMeters">Ширина помещения.</param>
    /// <returns>Успешный результат с геометрией либо доменную ошибку.</returns>
    public static Result<CeilingGeometry, DomainError> CreateRectangle(
        decimal lengthMeters,
        decimal widthMeters)
    {
        var contourResult = Contour.CreateRectangle(lengthMeters, widthMeters);

        return contourResult.IsFailure
            ? contourResult.Error
            : Create(contourResult.Value);
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 3, MidpointRounding.AwayFromZero);
}

