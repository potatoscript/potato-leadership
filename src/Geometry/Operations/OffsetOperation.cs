using Cad.Geometry.Primitives;

namespace Cad.Geometry.Operations
{
    public static class OffsetOperation
    {
        public static Line2D Offset(Line2D line, double distance)
        {
            // Simplified example
            var dx = line.End.X - line.Start.X;
            var dy = line.End.Y - line.Start.Y;

            var length = Math.Sqrt(dx * dx + dy * dy);
            var ox = -dy / length * distance;
            var oy = dx / length * distance;

            return new Line2D(
                new Point2D(line.Start.X + ox, line.Start.Y + oy),
                new Point2D(line.End.X + ox, line.End.Y + oy)
            );
        }
    }
}
