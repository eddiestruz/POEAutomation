using PhotoEditorPannel.Abstraction;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using static System.Windows.Forms.Control;

namespace PhotoEditor
{
    public class ScreenHandler
    {
        public ControlsHandler Controls;

        public Bitmap originalImage;
        public Bitmap backBuffer;
        public IDrawer screenDrawer;
        public IDrawer colorSelectionDrawer;
        public IDrawer areaSelectionDrawer;
        public ObjectDrawer objectDrawer;

        private Graphics graphics;
        public ScreenZoomTranslator ScreenZoomTranslator;

        public Point ScrollPosition => Controls.Screen.AutoScrollPosition;

        public int currentZoom = 1;

        public ScreenHandler(ControlCollection Controls)
        {
            ScreenZoomTranslator = new ScreenZoomTranslator();
            this.Controls = new ControlsHandler(Controls, ScreenZoomTranslator);
            this.Controls.Controls = Controls;
            screenDrawer = new ScreenDrawer(ScreenZoomTranslator);
            colorSelectionDrawer = new ColorSelectionDrawer(ScreenZoomTranslator);
            objectDrawer = new ObjectDrawer(ScreenZoomTranslator);
            areaSelectionDrawer = new AreaSelectionDrawer(ScreenZoomTranslator);
        }

        public void SetImage(Bitmap image)
        {
            ScreenZoomTranslator.SetImageSize(image.Width, image.Height);
            originalImage = image;
        }

        internal void SetObjectImage(Bitmap image)
        {
            objectDrawer.ImageObject = image;
        }

        public void UpdateMousePossition(Point location)
        {
            //ScreenZoomTranslator.lastMousePosition = ScreenZoomTranslator.TranslateScreenToImageCoordinatesZoom(location);
            ScreenZoomTranslator.lastMousePosition = ScreenZoomTranslator.TranslateScreenToImageCoordinates(location);
        }

        public void Screen_Scroll(object sender, ScrollEventArgs e)
        {
            Controls.Screen.Invalidate();
        }

        public void DrawLine(Point location, Color color, int brushSize)
        {
            screenDrawer.DrawingPen = new Pen(color, brushSize);
            screenDrawer.Draw(location);
        }

        public void DrawColorSelectionRect(Point location)
        {
            colorSelectionDrawer.Draw(location);
        }

        public void DrawAreaSelectionRect(Point location)
        {
            areaSelectionDrawer.Draw(location);
        }

        public void DrawObject(Point location)
        {
            objectDrawer.Draw(location);
        }

        public void DrawColorRect(Point location, Color color, int size)
        {
            objectDrawer.DrawColorRect(location, color, size);
        }

        public void RefreshScreen(object sender, PaintEventArgs e)
        {
            var sw = Stopwatch.StartNew();

            Graphics g = e.Graphics;
            g.Clear(Color.White); // Clear background to avoid artifacts

            if (backBuffer != null)
            {
                Rectangle srcRect = new Rectangle(
                    -Controls.Screen.AutoScrollPosition.X,
                    -Controls.Screen.AutoScrollPosition.Y,
                    Controls.Screen.Width - Controls.Screen.AutoScrollPosition.X,
                    Controls.Screen.Height - Controls.Screen.AutoScrollPosition.Y);

                g.DrawImage(backBuffer, 0, 0, srcRect, GraphicsUnit.Pixel);

                g.DrawImage(screenDrawer.DrawingLayer, 0, 0, srcRect, GraphicsUnit.Pixel);
                g.DrawImage(colorSelectionDrawer.DrawingLayer, 0, 0, srcRect, GraphicsUnit.Pixel);
                g.DrawImage(areaSelectionDrawer.DrawingLayer, 0, 0, srcRect, GraphicsUnit.Pixel);

                g.DrawImage(objectDrawer.DrawingLayer, 0, 0, srcRect, GraphicsUnit.Pixel);
            }

            sw.Stop();
            Console.WriteLine($"RefreshScreen {sw.ElapsedMilliseconds}");
        }

        public void MakeZoom(int delta)
        {
            currentZoom = ScreenZoomTranslator.ZoomMultiplier + (delta > 0 ? 1 : -1);
            currentZoom = Math.Max(1, Math.Min(currentZoom, 13));

            SetZoom();
        }

        public void SetZoom()
        {
            if (currentZoom != 0)
            {
                ScreenZoomTranslator.ZoomMultiplier = currentZoom;
                RebuildBackBuffer();
                Controls.Screen.AutoScrollMinSize = new Size(ScreenZoomTranslator.ScaledWidth, ScreenZoomTranslator.ScaledHeight);
                Controls.Screen.Invalidate();
            }
        }

        public void SetZoom(int wantedZoom)
        {
            currentZoom = wantedZoom;
            ScreenZoomTranslator.ZoomMultiplier = wantedZoom;
            RebuildBackBuffer();
            Controls.Screen.AutoScrollMinSize = new Size(ScreenZoomTranslator.ScaledWidth, ScreenZoomTranslator.ScaledHeight);
            Controls.Screen.Invalidate();
        }

        public void SetupBackBuffer()
        {
            if (originalImage != null)
            {
                Dispose();

                //backBuffer = new Bitmap(originalImage.Width, originalImage.Height);
                //screenDrawer.DrawingLayer = new Bitmap(originalImage.Width, originalImage.Height, PixelFormat.Format32bppArgb);
                //colorSelectionDrawer.DrawingLayer = new Bitmap(originalImage.Width, originalImage.Height, PixelFormat.Format32bppArgb);
                //areaSelectionDrawer.DrawingLayer = new Bitmap(originalImage.Width, originalImage.Height, PixelFormat.Format32bppArgb);
                //objectDrawer.DrawingLayer = new Bitmap(originalImage.Width, originalImage.Height, PixelFormat.Format32bppArgb);

                backBuffer = new Bitmap(originalImage.Width, originalImage.Height, PixelFormat.Format32bppArgb);
                screenDrawer.DrawingLayer = backBuffer;
                colorSelectionDrawer.DrawingLayer = backBuffer;
                areaSelectionDrawer.DrawingLayer = backBuffer;
                objectDrawer.DrawingLayer = backBuffer;

                graphics = Graphics.FromImage(backBuffer);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                graphics.DrawImage(originalImage, 0, 0, originalImage.Width, originalImage.Height);

                ClearLayers();
            }
        }

        private void Dispose()
        {
            backBuffer?.Dispose();
            screenDrawer.DrawingLayer?.Dispose();
            colorSelectionDrawer.DrawingLayer?.Dispose();
            areaSelectionDrawer.DrawingLayer?.Dispose();
            objectDrawer.DrawingLayer?.Dispose();
        }

        private void ClearLayers()
        {
            ClearLayer(screenDrawer.DrawingLayer);
            ClearLayer(colorSelectionDrawer.DrawingLayer);
            ClearLayer(areaSelectionDrawer.DrawingLayer);
            ClearLayer(objectDrawer.DrawingLayer);
        }

        private void ClearLayer(Bitmap layer)
        {
            using (Graphics g = Graphics.FromImage(layer))
            {
                g.Clear(Color.Transparent);
            }
        }

        private void RebuildBackBuffer()
        {
            if (originalImage == null)
                return;

            float zoom = ScreenZoomTranslator.ZoomMultiplier;
            if (zoom <= 0) zoom = 1f;

            int zoomedWidth = (int)(originalImage.Width * zoom);
            int zoomedHeight = (int)(originalImage.Height * zoom);

            backBuffer?.Dispose();
            backBuffer = new Bitmap(zoomedWidth, zoomedHeight);

            using (Graphics g = Graphics.FromImage(backBuffer))
            {
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                g.ScaleTransform(zoom, zoom);

                g.DrawImage(originalImage, new Point(0, 0));

                if (screenDrawer?.DrawingLayer != null)
                {
                    screenDrawer.DrawingLayer = new Bitmap(zoomedWidth, zoomedHeight);
                    g.DrawImage(screenDrawer.DrawingLayer, new Point(0, 0));
                }
                if (colorSelectionDrawer?.DrawingLayer != null)
                {
                    colorSelectionDrawer.DrawingLayer = new Bitmap(zoomedWidth, zoomedHeight);
                    g.DrawImage(colorSelectionDrawer.DrawingLayer, new Point(0, 0));
                }
                if (areaSelectionDrawer?.DrawingLayer != null)
                {
                    areaSelectionDrawer.DrawingLayer = new Bitmap(zoomedWidth, zoomedHeight);
                    g.DrawImage(areaSelectionDrawer.DrawingLayer, new Point(0, 0));
                }
                if (objectDrawer?.DrawingLayer != null)
                {
                    objectDrawer.DrawingLayer = new Bitmap(zoomedWidth, zoomedHeight);
                    g.DrawImage(objectDrawer.DrawingLayer, new Point(0, 0));
                }
            }
        }

        internal void ClearColorSelectionDrawing()
        {
            colorSelectionDrawer.ClearDrawing();
        }

        internal void ClearAreaSelectionDrawing()
        {
            areaSelectionDrawer.ClearDrawing();
        }

        internal void CalcColorSelectionRect(Point location)
        {
            colorSelectionDrawer.CalcRect(location);
        }
    }
}
