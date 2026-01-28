using Cad.Geometry.Operations;
using Cad.Geometry.Primitives;
using Xunit;

public class OffsetOperationTests
{
    [Fact]
    public void Offset_HorizontalLine_ProducesParallelLine()
    {
        var line = new Line2D(
            new Point2D(0, 0),
            new Point2D(10, 0)
        );

        var offset = OffsetOperation.Offset(line, 2);

        Assert.Equal(0, offset.Start.X, 6);
        Assert.Equal(2, offset.Start.Y, 6);
        Assert.Equal(10, offset.End.X, 6);
        Assert.Equal(2, offset.End.Y, 6);
    }
}
