using System.Drawing;

namespace CSDX.Tests.Shapes
{
    [TestClass]
    public class RectangleTests
    {
        [TestMethod]
        public void Draw_FillsExactlyTheRectangle() {
            using var canvas = new OffscreenCanvas();
            canvas.Draw(() => new CSDX.Shapes.Rectangle(10, 20, 30, 40).Draw(Color.Green));

            canvas.AssertPixel(10, 20, Color.Green);
            canvas.AssertPixel(39, 59, Color.Green);
            canvas.AssertPixel(9, 20, Color.White);
            canvas.AssertPixel(40, 59, Color.White);
            canvas.AssertPixel(39, 60, Color.White);
        }

        [TestMethod]
        public void Draw_WithRadii_RoundsTheCorners() {
            using var canvas = new OffscreenCanvas();
            canvas.Draw(() => new CSDX.Shapes.Rectangle(10, 10, 60, 60, 20, 20).Draw(Color.Blue));

            canvas.AssertPixel(40, 40, Color.Blue);
            canvas.AssertPixel(40, 10, Color.Blue);
            canvas.AssertPixel(10, 10, Color.White);
            canvas.AssertPixel(69, 69, Color.White);
        }
    }
}
