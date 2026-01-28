namespace Cad.Geometry.Primitives
{
    public class Beam2D
    {
        public Line2D CenterLine { get; }
        public double Width { get; }

        public Beam2D(Line2D centerLine, double width)
        {
            CenterLine = centerLine;
            Width = width;
        }
    }
}
