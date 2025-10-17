using PhotoEditorPannel.Abstraction;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor
{
    public class ScreenDrawer : IDrawer
    {
        public Rectangle ScreenDisplayedRect { get; set; }

        public Bitmap DrawingLayer { get; set; }

        public Pen DrawingPen { get; set; }
        public Rectangle ImagePixelRect { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public List<Point> ShapePoints { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public bool IsActive { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        ScreenZoomTranslator screenZoomTranslator;

        public ScreenDrawer(ScreenZoomTranslator screenZoomTranslator)
        {
            this.screenZoomTranslator = screenZoomTranslator;
            DrawingPen = new Pen(Color.Red, 2);
        }

        public void Draw(Point location)
        {
            Point currentPos = screenZoomTranslator.TranslateScreenToImageCoordinates(location);
            currentPos = GetSnappedPixelPoint(currentPos);
            using (var g = Graphics.FromImage(DrawingLayer))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

                int size = (int)DrawingPen.Width * screenZoomTranslator.ZoomMultiplier;
                Rectangle rect = new Rectangle(currentPos.X, currentPos.Y, size, size);
                using (SolidBrush brush = new SolidBrush(DrawingPen.Color))
                {
                    g.FillRectangle(brush, rect);
                }
            }
            screenZoomTranslator.lastMousePosition = currentPos;
            screenZoomTranslator.Screen.Invalidate(); 
        }

        public Point GetSnappedPixelPoint(Point point)
        {
            if (screenZoomTranslator.ZoomMultiplier <= 0) screenZoomTranslator.ZoomMultiplier = 1;

            int pixelSize = screenZoomTranslator.ZoomMultiplier;

            int snappedX = ((point.X - 1) / pixelSize) * pixelSize;
            int snappedY = ((point.Y - 1) / pixelSize) * pixelSize;

            return new Point(snappedX, snappedY);
        }

        public void ClearDrawing()
        {
            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent); 
                screenZoomTranslator.Screen.Invalidate(); // Refresh the screen to reflect the cleared state
            }
        }

        public void CalcRect(Point location)
        {
            throw new System.NotImplementedException();
        }

        public List<ColorPoint> AddMissingShapePoints(int zoomMultiplier)
        {
            throw new System.NotImplementedException();
        }
    }
}
