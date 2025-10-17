using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction.RectDrawing
{
    internal class ColorsSelection : PointsSelectionBase
    {
        public List<Color> SelectedColors { get; set; }
        public Dictionary<int, SelectedRow> selectedRows { get; set; }

        public ColorsSelection(ColorService colorService) : base(colorService)
        {
            SelectedColors = new List<Color>();
            selectedRows = new Dictionary<int, SelectedRow>();

            SelectedColor = Color.Red;
        }

        public void InitSelectedColors(double similarityThreshold)
        {
            selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in SelectedPoint)
            {
                int orgY = selection.Point.Y;
                int orgX = selection.Point.X;

                AddOrUpdateDict(orgY, orgX);
            }

            SelectedColors = GetRelevantColors(similarityThreshold);
        }

        public void InitSelectedColorsFinalize(double similarityThreshold)
        {
            selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in SelectedPoint)
            {
                AddOrUpdateDict(selection.Point.Y, selection.Point.X);
            }

            SelectedColors = GetRelevantColors(similarityThreshold);
        }

        private void AddOrUpdateDict(int orgY, int orgX)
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

        private List<Color> GetRelevantColors(double similarityThreshold)
        {
            int h = colorService.imagePixels.GetLength(0);
            int w = colorService.imagePixels.GetLength(1);
            foreach (var row in selectedRows)
            {
                for (int i = row.Value.startingIndex; i <= row.Value.lastIndex; i++)
                {
                    if (i < w && row.Key < h)
                    {
                        SelectedColors.Add(colorService.imagePixels[row.Key, i]);
                    }
                }
            }

            List<Color> uniqueColors = new List<Color>();
            foreach (var color in SelectedColors)
            {
                if (!uniqueColors.Any(uc => AreColorsSimilar(uc, color, similarityThreshold)))
                {
                    uniqueColors.Add(color);
                }
            }

            return uniqueColors;
        }
    }
}
