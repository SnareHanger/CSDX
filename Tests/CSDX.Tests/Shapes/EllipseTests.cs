using System.Drawing;

namespace CSDX.Tests.Shapes
{
    [TestClass]
    public class EllipseTests
    {
        [TestMethod]
        public void Draw_FillsInsideTheRadiiOnly() {
            using var canvas = new OffscreenCanvas();
            canvas.Draw(() => new CSDX.Shapes.Ellipse(50, 50, 30, 10).Draw(Color.Red));

            canvas.AssertPixel(50, 50, Color.Red);
            canvas.AssertPixel(75, 50, Color.Red);
            canvas.AssertPixel(85, 50, Color.White);
            canvas.AssertPixel(50, 65, Color.White);
        }
    }
}
