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

            RectColor = Color.Red;
        }

        public void InitSelectedColors(double similarityThreshold)
        {
            selectedRows = new Dictionary<int, SelectedRow>();

            foreach (var selection in SelectedPoint)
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

            foreach (var row in selectedRows)
            {
                for (int i = row.Value.startingIndex; i <= row.Value.lastIndex; i++)
                {
                    SelectedColors.Add(colorService.imagePixels[row.Key, i]);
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

            SelectedColors = uniqueColors;
        }
    }
}
