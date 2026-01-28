using Cad.Geometry.Primitives;

namespace Cad.Geometry
{
    public interface IGeometryEngine
    {
        Beam2D CreateBeam(Point2D start, Point2D end, double width);
    }
}
