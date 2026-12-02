namespace CeilingCRM.Domain.Rooms.Geometry;

internal static class GeometryMath
{
    private const decimal Tolerance = 0.000_1m;

    internal static bool HasSelfIntersections(IReadOnlyList<Point2D> closedPoints) =>
        ContoursIntersect(closedPoints, closedPoints, checkSelfIntersection: true);

    internal static bool ContoursIntersect(
        IReadOnlyList<Point2D> first,
        IReadOnlyList<Point2D> second) =>
        ContoursIntersect(first, second, checkSelfIntersection: false);

    internal static bool IsPointInsideContour(
        Point2D point,
        IReadOnlyList<Point2D> closedContour)
    {
        var inside = false;

        for (var current = 0; current < closedContour.Count - 1; current++)
        {
            var next = current + 1;
            var first = closedContour[current];
            var second = closedContour[next];

            if (IsPointOnSegment(point, first, second))
            {
                return true;
            }

            var crossesHorizontalRay = (first.Y > point.Y) != (second.Y > point.Y);

            if (!crossesHorizontalRay)
            {
                continue;
            }

            var intersectionX = first.X
                + ((point.Y - first.Y) * (second.X - first.X) / (second.Y - first.Y));

            if (intersectionX > point.X)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    private static bool ContoursIntersect(
        IReadOnlyList<Point2D> first,
        IReadOnlyList<Point2D> second,
        bool checkSelfIntersection)
    {
        var firstEdgeCount = first.Count - 1;
        var secondEdgeCount = second.Count - 1;

        for (var firstIndex = 0; firstIndex < firstEdgeCount; firstIndex++)
        {
            for (var secondIndex = 0; secondIndex < secondEdgeCount; secondIndex++)
            {
                if (checkSelfIntersection)
                {
                    if (secondIndex <= firstIndex)
                    {
                        continue;
                    }

                    var adjacent = secondIndex == firstIndex + 1
                        || (firstIndex == 0 && secondIndex == firstEdgeCount - 1);

                    if (adjacent)
                    {
                        continue;
                    }
                }

                if (SegmentsIntersect(
                    first[firstIndex],
                    first[firstIndex + 1],
                    second[secondIndex],
                    second[secondIndex + 1]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static bool SegmentsIntersect(
        Point2D firstStart,
        Point2D firstEnd,
        Point2D secondStart,
        Point2D secondEnd)
    {
        var orientation1 = Orientation(firstStart, firstEnd, secondStart);
        var orientation2 = Orientation(firstStart, firstEnd, secondEnd);
        var orientation3 = Orientation(secondStart, secondEnd, firstStart);
        var orientation4 = Orientation(secondStart, secondEnd, firstEnd);

        if (orientation1 != orientation2 && orientation3 != orientation4)
        {
            return true;
        }

        return (orientation1 == 0 && IsPointOnSegment(secondStart, firstStart, firstEnd))
            || (orientation2 == 0 && IsPointOnSegment(secondEnd, firstStart, firstEnd))
            || (orientation3 == 0 && IsPointOnSegment(firstStart, secondStart, secondEnd))
            || (orientation4 == 0 && IsPointOnSegment(firstEnd, secondStart, secondEnd));
    }

    private static int Orientation(Point2D first, Point2D second, Point2D third)
    {
        var value = ((second.Y - first.Y) * (third.X - second.X))
            - ((second.X - first.X) * (third.Y - second.Y));

        if (Math.Abs(value) <= Tolerance)
        {
            return 0;
        }

        return value > 0m ? 1 : 2;
    }

    private static bool IsPointOnSegment(Point2D point, Point2D start, Point2D end) =>
        point.X <= Math.Max(start.X, end.X) + Tolerance
        && point.X >= Math.Min(start.X, end.X) - Tolerance
        && point.Y <= Math.Max(start.Y, end.Y) + Tolerance
        && point.Y >= Math.Min(start.Y, end.Y) - Tolerance
        && Orientation(start, end, point) == 0;
}

