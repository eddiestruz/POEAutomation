using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction.RectDrawing
{
    internal abstract class PointsSelectionBase
    {
        public bool IsDown { get; set; }

        public Rectangle Rect { get; set; }

        public int xDown { get; set; }
        public int yDown { get; set; }
        public int xUp { get; set; }
        public int yUp { get; set; }

        public float FloatingSize = 1;
        public List<ColorPoint> SelectedPoint { get; set; }
        protected ColorService colorService;
        public Color SelectedColor = Color.YellowGreen;

        public PointsSelectionBase(ColorService colorService)
        {
            Rect = new Rectangle();
            SelectedPoint = new List<ColorPoint>();
            this.colorService = colorService;
        }

        public void CalcRectPoints()
        {
            SelectedPoint = new List<ColorPoint>();

            for (int y = Rect.Top; y <= Rect.Bottom; y++)
            {
                for (int x = Rect.Left; x <= Rect.Right; x++)
                {
                    ColorPoint colorPoint = new ColorPoint(new Point(x, y), Color.Black, 1);
                    SelectedPoint.Add(colorPoint);
                }
            }
        }

        public void SetPoints(List<ColorPoint> points)
        {
            SelectedPoint = points;
            //foreach (var point in SelectedPoint)
            //{
            //    var zoomedPoint = new Point( point.Point.X / zoom, point.Point.Y / zoom );
            //    ZoomedSelectedPoint.Add(new ColorPoint(zoomedPoint, point.Color, point.BrushingSize));
            //}
        }

        public void CalcRectPointsForColor()
        {
            //int correctedZoom = zoomMultiplier * 2;
            SelectedPoint = new List<ColorPoint>();

            for (int y = Rect.Top; y <= Rect.Bottom; y++)
            {
                for (int x = Rect.Left; x <= Rect.Right; x++)
                {
                    ColorPoint colorPoint = new ColorPoint(new Point(x, y), Color.Black, 1);
                    SelectedPoint.Add(colorPoint);
                }
            }
        }

        public void CalcRectPointsForColor(Point startingPoint, Point endPoint)
        {
            SelectedPoint = new List<ColorPoint>();

            for (int y = startingPoint.Y; y <= endPoint.Y; y++)
            {
                for (int x = startingPoint.X; x <= endPoint.X; x++)
                {
                    ColorPoint colorPoint = new ColorPoint(new Point(x, y), Color.Black, 1);
                    SelectedPoint.Add(colorPoint);
                }
            }
        }

        public void UpdateRect()
        {
            int leftDown = Math.Min(xDown, xUp);
            int rightDown = Math.Max(xDown, xUp);
            int leftUp = Math.Min(yDown, yUp);
            int rightUp = Math.Max(yDown, yUp);

            Rect = new Rectangle(leftDown, leftUp, Math.Abs(rightDown - leftDown), Math.Abs(rightUp - leftUp));
        }

        public void DrawPoint(Graphics graphics, Point point, Color color)
        {
            var rectangle = new Rectangle(point, new Size(1, 1));

            using (Pen pen = new Pen(color, 3))
            {
                graphics.DrawRectangle(pen, rectangle);
            }
        }

        public void DrawPoints(Graphics graphics)
        {
            if (SelectedPoint.Count > 0)
            {
                foreach (var point in SelectedPoint)
                {
                    graphics.FillRectangle(new SolidBrush(point.Color), (point.Point.X), (point.Point.Y), point.BrushingSize, point.BrushingSize);
                }
            }
        }

        public Dictionary<int, SelectedRow> InitSelectedRows(List<ColorPoint> selectedPoints)
        {
            var selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in selectedPoints)
            {
                int orgY = selection.Point.Y;
                int orgX = selection.Point.X;

                if (selectedRows.TryGetValue(orgY, out SelectedRow row))
                {
                    if (row.startingIndex > orgX)
                    {
                        selectedRows[orgY].startingIndex = orgX;
                    }
                    if (row.lastIndex < orgX)
                    {
                        selectedRows[orgY].lastIndex = orgX;
                    }
                }
                else //New Key
                {
                    selectedRows[orgY] = new SelectedRow(orgX, orgX);
                }
            }

            return selectedRows;
        }

        public virtual Dictionary<int, SelectedRow> InitSelectedRowsOnClear(List<ColorPoint> selectedPoints)
        {
            var selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in selectedPoints)
            {
                int orgY = selection.Point.Y;
                int orgX = selection.Point.X;

                if (orgY >= 0 && orgX >= 0)
                {
                    if (selectedRows.TryGetValue(orgY, out SelectedRow row))
                    {
                        if (row.startingIndex > orgX)
                        {
                            selectedRows[orgY].startingIndex = orgX;
                        }
                        if (row.lastIndex < orgX)
                        {
                            selectedRows[orgY].lastIndex = orgX;
                        }
                    }
                    else //New Key
                    {
                        selectedRows[orgY] = new SelectedRow(orgX, orgX);
                    }
                }
            }

            return selectedRows;
        }

        public static bool AreColorsSimilar(Color c1, Color c2, double threshold)
        {
            int redDifference = Math.Abs(c1.R - c2.R);
            int greenDifference = Math.Abs(c1.G - c2.G);
            int blueDifference = Math.Abs(c1.B - c2.B);
            double distance = Math.Sqrt(redDifference * redDifference + greenDifference * greenDifference + blueDifference * blueDifference);

            return distance <= threshold;
        }
    }
}
