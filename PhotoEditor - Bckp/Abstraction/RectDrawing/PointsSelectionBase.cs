using System;
using System.Collections.Generic;
using System.Drawing;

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

        public List<Point> SelectedPoint { get; set; }

        protected ColorService colorService;
        protected Color RectColor = Color.YellowGreen;

        public PointsSelectionBase(ColorService colorService)
        {
            Rect = new Rectangle();
            this.colorService = colorService;
        }

        public void CalcRectPoints()
        {
            SelectedPoint = new List<Point>();

            for (int y = Rect.Top; y <= Rect.Bottom; y++)
            {
                for (int x = Rect.Left; x <= Rect.Right; x++)
                {
                    SelectedPoint.Add(new Point(x, y));
                }
            }
        }

        public void DrawRect(Graphics graphics)
        {
            int leftDown = Math.Min(xDown, xUp);
            int rightDown = Math.Max(xDown, xUp);
            int leftUp = Math.Min(yDown, yUp);
            int rightUp = Math.Max(yDown, yUp);

            Rect = new Rectangle(leftDown, leftUp, Math.Abs(rightDown - leftDown), Math.Abs(rightUp - leftUp));

            using (Pen pen = new Pen(RectColor, 3))
            {
                graphics.DrawRectangle(pen, Rect);
            }
        }

        public Dictionary<int, SelectedRow> InitSelectedRows(List<Point> selectedPoints)
        {
            var selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in selectedPoints)
            {
                if (selectedRows.TryGetValue(selection.Y, out SelectedRow row))
                {
                    if (row.startingIndex > selection.X)
                    {
                        selectedRows[selection.Y].startingIndex = selection.X;
                    }
                    if (row.lastIndex < selection.X)
                    {
                        selectedRows[selection.Y].lastIndex = selection.X;
                    }
                }
                else //New Key
                {
                    selectedRows[selection.Y] = new SelectedRow(selection.X, selection.X);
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
