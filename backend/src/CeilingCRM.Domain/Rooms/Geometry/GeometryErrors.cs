using CeilingCRM.Domain.Common.Errors;

namespace CeilingCRM.Domain.Rooms.Geometry;

public static class GeometryErrors
{
    /// <summary>
    /// Создаёт ошибку сегмента нулевой длины.
    /// </summary>
    /// <returns>Доменная ошибка длины сегмента.</returns>
    public static DomainError SegmentHasZeroLength() => new(
        "geometry.segment.zero_length",
        "Geometry segment must have a positive length.");

    /// <summary>
    /// Создаёт ошибку построения дуги по точкам на одной прямой.
    /// </summary>
    /// <returns>Доменная ошибка контрольных точек дуги.</returns>
    public static DomainError ArcPointsAreCollinear() => new(
        "geometry.arc.collinear_points",
        "An arc cannot be created from collinear points.");

    /// <summary>
    /// Создаёт ошибку недостаточного количества сегментов контура.
    /// </summary>
    /// <returns>Доменная ошибка состава контура.</returns>
    public static DomainError ContourHasTooFewSegments() => new(
        "geometry.contour.too_few_segments",
        "A contour must contain at least two connected segments.");

    /// <summary>
    /// Создаёт ошибку незамкнутого контура.
    /// </summary>
    /// <returns>Доменная ошибка замыкания контура.</returns>
    public static DomainError ContourIsNotClosed() => new(
        "geometry.contour.not_closed",
        "Contour segments must form a closed chain.");

    /// <summary>
    /// Создаёт ошибку самопересечения контура.
    /// </summary>
    /// <returns>Доменная ошибка пересечения.</returns>
    public static DomainError ContourSelfIntersects() => new(
        "geometry.contour.self_intersection",
        "A contour cannot intersect itself.");

    /// <summary>
    /// Создаёт ошибку контура без положительной площади.
    /// </summary>
    /// <returns>Доменная ошибка площади.</returns>
    public static DomainError ContourHasNoArea() => new(
        "geometry.contour.no_area",
        "A contour must enclose a positive area.");

    /// <summary>
    /// Создаёт ошибку внутреннего контура за пределами помещения.
    /// </summary>
    /// <returns>Доменная ошибка расположения внутреннего контура.</returns>
    public static DomainError InnerContourIsOutside() => new(
        "geometry.inner_contour.outside",
        "An inner contour must be fully contained by the outer contour.");

    /// <summary>
    /// Создаёт ошибку пересечения или вложенности внутренних контуров.
    /// </summary>
    /// <returns>Доменная ошибка внутренних контуров.</returns>
    public static DomainError InnerContoursIntersect() => new(
        "geometry.inner_contours.intersection",
        "Inner contours cannot intersect or overlap.");

    /// <summary>
    /// Создаёт ошибку неположительной итоговой площади потолка.
    /// </summary>
    /// <returns>Доменная ошибка итоговой площади.</returns>
    public static DomainError ResultingAreaIsInvalid() => new(
        "geometry.area.invalid",
        "Inner contours cannot occupy the entire ceiling area.");
}

