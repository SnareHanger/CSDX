using System.Drawing;

namespace CSDX.Tests
{
    [TestClass]
    public class CoreTests
    {
        [TestMethod]
        public void ToColor4_ScalesChannelsToUnitRange() {
            var color = Core.ToColor4(Color.FromArgb(51, 255, 102, 0));

            Assert.AreEqual(1f, color.R, 0.001f);
            Assert.AreEqual(0.4f, color.G, 0.001f);
            Assert.AreEqual(0f, color.B, 0.001f);
            Assert.AreEqual(0.2f, color.A, 0.001f);
        }

        [TestMethod]
        public void SetWindowSize_UpdatesWindow() {
            var core = new Core();
            core.SetWindowSize(320, 240, Color.Navy);

            Assert.AreEqual(320, core.Window.Width);
            Assert.AreEqual(240, core.Window.Height);
            Assert.AreEqual(Color.Navy, core.Window.BackgroundColor);
        }
    }
}
