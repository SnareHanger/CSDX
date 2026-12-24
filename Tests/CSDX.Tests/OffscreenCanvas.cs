using System;
using System.Drawing;
using System.Drawing.Imaging;
using Vortice.Direct2D1;
using Vortice.DXGI;
using Vortice.Mathematics;
using Color = System.Drawing.Color;

namespace CSDX.Tests
{
    /// <summary>
    /// Points Core's shared Direct2D target at an in-memory bitmap, so shapes can be
    /// drawn and checked without opening a window or needing a GPU.
    /// </summary>
    internal sealed class OffscreenCanvas : IDisposable
    {
        private const int Size = 100;
        private readonly Bitmap _bitmap = new Bitmap(Size, Size, PixelFormat.Format32bppRgb);
        private readonly ID2D1Factory _factory;
        private readonly ID2D1DCRenderTarget _target;

        public OffscreenCanvas() {
            _factory = D2D1.D2D1CreateFactory<ID2D1Factory>(FactoryType.SingleThreaded);
            _target = _factory.CreateDCRenderTarget(new RenderTargetProperties(
                RenderTargetType.Software,
                new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Ignore),
                96, 96, RenderTargetUsage.None, FeatureLevel.Default));

            Core.D2DFactory = _factory;
            Core.D2DRenderTarget = _target;
        }

        /// <summary>Runs the drawing code on a white background.</summary>
        public void Draw(Action draw) {
            using var graphics = Graphics.FromImage(_bitmap);
            IntPtr hdc = graphics.GetHdc();
            try {
                _target.BindDC(hdc, new RectI(0, 0, Size, Size));
                _target.BeginDraw();
                _target.Clear(Core.ToColor4(Color.White));
                draw();
                _target.EndDraw().CheckError();
            } finally {
                graphics.ReleaseHdc(hdc);
            }
        }

        public void AssertPixel(int x, int y, Color expected) {
            Color actual = _bitmap.GetPixel(x, y);
            Assert.AreEqual(
                expected.ToArgb().ToString("X8"),
                actual.ToArgb().ToString("X8"),
                $"Unexpected color at ({x}, {y}).");
        }

        public void Dispose() {
            Core.D2DRenderTarget = null;
            Core.D2DFactory = null;
            _target.Dispose();
            _factory.Dispose();
            _bitmap.Dispose();
        }
    }
}
