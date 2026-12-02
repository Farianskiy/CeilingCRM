namespace CeilingCRM.Domain.Rooms.Geometry;

public interface IContourSegment
{
    Point2D Start { get; }

    Point2D End { get; }

    decimal LengthMeters { get; }

    decimal SignedAreaContribution { get; }

    bool IsCurved { get; }

    /// <summary>
    /// Возвращает последовательность точек для проверки пересечений и визуализации.
    /// </summary>
    /// <returns>Точки сегмента от начала до конца.</returns>
    IReadOnlyList<Point2D> Approximate();
}

