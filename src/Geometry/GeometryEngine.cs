using Cad.Geometry.Primitives;

namespace Cad.Geometry
{
    public class GeometryEngine : IGeometryEngine
    {
        public Beam2D CreateBeam(Point2D start, Point2D end, double width)
        {
            var centerLine = new Line2D(start, end);
            return new Beam2D(centerLine, width);
        }
    }
}
