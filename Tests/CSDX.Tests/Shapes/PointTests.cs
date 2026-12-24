using System.Drawing;

namespace CSDX.Tests.Shapes
{
    [TestClass]
    public class PointTests
    {
        [TestMethod]
        public void Draw_MarksOnlyTheAreaAroundThePoint() {
            using var canvas = new OffscreenCanvas();
            // A point is a radius 1 ellipse, so centering it on a pixel fully covers that pixel.
            canvas.Draw(() => new CSDX.Shapes.Point(20.5f, 30.5f).Draw(Color.Blue));

            canvas.AssertPixel(20, 30, Color.Blue);
            canvas.AssertPixel(23, 30, Color.White);
            canvas.AssertPixel(20, 33, Color.White);
        }
    }
}
