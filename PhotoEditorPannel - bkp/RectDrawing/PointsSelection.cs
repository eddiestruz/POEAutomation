using System;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor.Abstraction.RectDrawing
{
    internal class PointsSelection : PointsSelectionBase
    {
        private int formWidth;
        private int formHeight;

        public int Size = 10;

        public PointsSelection(ColorService colorService, int formWidth, int formHeight) : base(colorService)
        {
            this.formWidth = formWidth;
            this.formHeight = formHeight;

            SelectedColor = Color.YellowGreen;
        }

        public List<ColorPoint> MakeSelectedPointFullImage()
        {
            if (SelectedPoint == null || SelectedPoint.Count <= 1)
            {
                SelectedPoint = new List<ColorPoint>();

                for (int x = 1; x < formWidth - 1; x++)
                {
                    var colorPointTop = new ColorPoint(new Point(x, 0), Color.Black, 1);
                    SelectedPoint.Add(colorPointTop);

                    var colorPointBottom = new ColorPoint(new Point(x, formHeight - 1), Color.Black, 1);
                    SelectedPoint.Add(colorPointBottom);
                }

                for (int y = 1; y < formHeight - 1; y++)
                {
                    var colorPointLeft = new ColorPoint(new Point(0, y), Color.Black, 1);
                    SelectedPoint.Add(colorPointLeft);  // Left edge
                    var colorPointRight = new ColorPoint(new Point(formWidth - 1, y), Color.Black, 1);
                    SelectedPoint.Add(colorPointRight);  // Right edge
                }
            }

            return SelectedPoint;
        }

        internal void GetBackOrgPart(Dictionary<int, SelectedRow> selectedRows)
        {
            int rows = colorService.imagePixels.GetLength(0);
            int w = colorService.imagePixels.GetLength(1);

            if (selectedRows != null)
            {
                foreach (KeyValuePair<int, SelectedRow> row in selectedRows)
                {
                    if (row.Key < rows)
                    {
                        for (int j = row.Value.startingIndex; j <= row.Value.lastIndex && j < w; j++)
                        {
                            colorService.imagePixels[row.Key, j] = colorService.orgImagePixels[row.Key, j];
                        }
                    }
                }
            }
        }

        internal void GetBackObjOrgPart(Dictionary<int, SelectedRow> selectedRows)
        {
            int rows = colorService.imagePixels.GetLength(0);
            int w = colorService.imagePixels.GetLength(1);

            var startRow = colorService.imageObject.AcceptedRect.Y;
            var startCol = colorService.imageObject.AcceptedRect.X;
            if (selectedRows != null)
            {
                foreach (KeyValuePair<int, SelectedRow> row in selectedRows)
                {
                    if (row.Key < rows)
                    {
                        for (int j = row.Value.startingIndex; j < row.Value.lastIndex && j < w; j++)
                        {
                            if (row.Key > startRow && row.Key < startRow + colorService.imageObject.ImagePixels.GetLength(0))
                            {
                                if (j > startCol && j < startCol + colorService.imageObject.ImagePixels.GetLength(1))
                                {
                                    colorService.imagePixels[row.Key, j] = colorService.imageObject.ImagePixels[row.Key - startRow, j - startCol];
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
