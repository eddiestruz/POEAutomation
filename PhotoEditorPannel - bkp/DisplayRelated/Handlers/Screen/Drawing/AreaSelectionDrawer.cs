using PhotoEditorPannel.Abstraction;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace PhotoEditor
{
    public class AreaSelectionDrawer : IDrawer
    {
        public Rectangle ScreenDisplayedRect { get; set; }
        public Rectangle ImagePixelRect { get; set; }
        public Bitmap DrawingLayer { get; set; }
        public Pen DrawingPen { get; set; }

        public List<Point> ShapePoints { get; set; }

        private Brush FillBrush { get; set; }
        public bool IsActive { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

        private ScreenZoomTranslator screenZoomTranslator;

        public AreaSelectionDrawer(ScreenZoomTranslator screenZoomTranslator)
        {
            this.screenZoomTranslator = screenZoomTranslator;
            DrawingPen = new Pen(Color.LightGreen, 2);
            FillBrush = new SolidBrush(Color.FromArgb(50, Color.LightGreen)); // semi-transparent

            ShapePoints = new List<Point>();
        }

        public void Draw(Point location)
        {
            if (ShapePoints.Count > 0)
            {
                Point lastPoint = ShapePoints[ShapePoints.Count - 1];
                AddInterpolatedPoints(lastPoint, location);
            }
            else
            {
                ShapePoints.Add(location);
            }

            ShapePoints.Add(location);

            Redraw();
        }


        private void AddInterpolatedPoints(Point from, Point to)
        {
            int dx = Math.Abs(to.X - from.X);
            int dy = Math.Abs(to.Y - from.Y);

            int steps = Math.Max(dx, dy); // How many steps needed

            if (steps == 0)
            {
                ShapePoints.Add(to);
                return;
            }

            float stepX = (to.X - from.X) / (float)steps;
            float stepY = (to.Y - from.Y) / (float)steps;

            for (int i = 1; i <= steps; i++)
            {
                int x = (int)(from.X + stepX * i);
                int y = (int)(from.Y + stepY * i);
                ShapePoints.Add(new Point(x, y));
                ShapePoints.Add(new Point(x, y));
            }
        }

        // IDrawer method: called to clear everything
        public void ClearDrawing()
        {
            ShapePoints.Clear();

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent);
            }

            //ScreenDisplayedRect = Rectangle.Empty;
            ImagePixelRect = Rectangle.Empty;

            screenZoomTranslator.Screen.Invalidate();
        }

        // IDrawer method: called when user finishes (mouse up) to "calculate" final area
        public void CalcRect(Point location)
        {
            if (ShapePoints.Count > 2)
            {
                ShapePoints.Add(ShapePoints[0]);

                Redraw();
            }
        }

        private void Redraw()
        {
            if (DrawingLayer == null || ShapePoints.Count < 2)
                return;

            using (Graphics g = Graphics.FromImage(DrawingLayer))
            {
                g.Clear(Color.Transparent);

                if (ShapePoints.Count > 1)
                {
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddLines(ShapePoints.ToArray());
                        path.CloseFigure();

                        g.FillPath(FillBrush, path);
                        g.DrawPath(DrawingPen, path);
                    }
                }
            }

            screenZoomTranslator.Screen.Invalidate();

            //if (!ShapePoints.First().Equals(ShapePoints.Last()))
            //{
            //    ShapePoints.Add(ShapePoints.First());
            //}
        }

        public List<ColorPoint> AddMissingShapePoints(int zoomMultiplier)
        {
            if (ShapePoints.Count > 0 && !ShapePoints.First().Equals(ShapePoints.Last()))
            {
                ShapePoints.Add(ShapePoints.First());
            }

            var areaPoints = new List<ColorPoint>();
            foreach (var shapePoints in ShapePoints)
            {
                var zoomedpoint = new Point(shapePoints.X / zoomMultiplier, shapePoints.Y / zoomMultiplier);
                areaPoints.Add(new ColorPoint(zoomedpoint, Color.Green, 1));
            }

            return areaPoints;
        }
    }
}
