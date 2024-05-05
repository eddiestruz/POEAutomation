using System;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor.Abstraction.RectDrawing
{
    internal class PointsSelection : PointsSelectionBase
    {
        private int formWidth;
        private int formHeight;

        public PointsSelection(ColorService colorService, int formWidth, int formHeight) : base(colorService)
        {
            this.formWidth = formWidth;
            this.formHeight = formHeight;

            RectColor = Color.YellowGreen;
        }

        public List<Point> MakeSelectedPointFullImage()
        {
            SelectedPoint = new List<Point>();

            for (int x = 1; x < formWidth - 1; x++)
            {
                SelectedPoint.Add(new Point(x, 0));  // Top edge
                SelectedPoint.Add(new Point(x, formHeight - 1));  // Bottom edge
            }

            for (int y = 1; y < formHeight - 1; y++)
            {
                SelectedPoint.Add(new Point(0, y));  // Left edge
                SelectedPoint.Add(new Point(this.formWidth - 1, y));  // Right edge
            }

            return SelectedPoint;
        }

        internal void GetBackOrgPart(Dictionary<int, SelectedRow> selectedRows)
        {
            foreach (KeyValuePair<int, SelectedRow> row in selectedRows)
            {
                for (int j = row.Value.startingIndex; j <= row.Value.lastIndex ; j++)
                {
                    colorService.imagePixels[row.Key, j]  = colorService.orgImagePixels[row.Key, j];               
                }
            }
        }
    }
}
