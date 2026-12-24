namespace CSDX.Tests.Shapes
{
    [TestClass]
    public class ShapeBaseTests
    {
        [TestMethod]
        public void Constructor_UsesCoreRenderTargetAndFactory() {
            using var canvas = new OffscreenCanvas();
            var shape = new CSDX.Shapes.ShapeBase();

            Assert.AreSame(Core.D2DRenderTarget, shape.renderTarget);
            Assert.AreSame(Core.D2DFactory, shape.factory);
        }
    }
}
