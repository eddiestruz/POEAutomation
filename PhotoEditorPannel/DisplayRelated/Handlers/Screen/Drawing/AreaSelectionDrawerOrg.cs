using PhotoEditorPannel.Abstraction;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor
{
    public class AreaSelectionDrawerOrg : IDrawer
    {
        public Rectangle ScreenDisplayedRect { get; set; }

        public Bitmap DrawingLayer { get; set; }

        public Pen DrawingPen { get; set; }
        public Rectangle ImagePixelRect { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Point> ShapePoints { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public bool IsActive { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        private ScreenZoomTranslator screenZoomTranslator;

        public AreaSelectionDrawerOrg(ScreenZoomTranslator screenZoomTranslator)
        {
            this.screenZoomTranslator = screenZoomTranslator;
            DrawingPen = new Pen(Color.LightGreen, 2);
        }

        public void Draw(Point location)
        {
            ScreenDisplayedRect = CreateRectangleFromPoints(screenZoomTranslator.lastMousePosition, location);

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent);
                g.DrawRectangle(DrawingPen, ScreenDisplayedRect);

                screenZoomTranslator.Screen.Invalidate(CreateAdjustedRectangle(ScreenDisplayedRect));
            }
        }

        public void ClearDrawing()
        {
            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent); // Clear the drawing layer to remove old drawings
                screenZoomTranslator.Screen.Invalidate(); // Refresh the screen to reflect the cleared state
            }
        }

        private Rectangle CreateRectangleFromPoints(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);
            return new Rectangle(x, y, width, height);
        }

        private Rectangle CreateAdjustedRectangle(Rectangle rect)
        {
            return new Rectangle(
                rect.X + screenZoomTranslator.Screen.AutoScrollPosition.X,
                rect.Y + screenZoomTranslator.Screen.AutoScrollPosition.Y,
                rect.Width,
                rect.Height);
        }

        public void CalcRect(Point location)
        {
            throw new NotImplementedException();
        }

        public List<ColorPoint> AddMissingShapePoints(int zoomMultiplier)
        {
            throw new NotImplementedException();
        }
    }
}
