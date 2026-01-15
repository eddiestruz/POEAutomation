using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class ColorsPanelHandler
    {
        IAction action;

        Button acceptbtn;
        Button rejectbtn;

        public Color DrawingColor { get; set; }
        public int BrushSize { get; set; }

        public ColorsPanelHandler(IAction action)
        {
            this.action = action;
        }

        public void DisplayColorSquares(Form form, Button acceptbtn, Button rejectbtn)
        {
            this.acceptbtn = acceptbtn;
            this.rejectbtn = rejectbtn;

            int panelSize, margin, maxPerRow, startX, x, y;
            InitStartingParams(form, out panelSize, out margin, out maxPerRow, out startX, out x, out y);

            ClearColorPanels(form);
            AddBrushingLabelField(form, startX, y);
            AddColorSimilarity(form, startX, y);

            int counter = 0;
            foreach (Color color in action.SelectedColors)
            {
                counter++;
                if (counter > 38)
                {
                    CheckIfToManyAndWriteNote(form, panelSize, x, y, counter);
                    break;
                }

                AddColorSquare(form, panelSize, margin, maxPerRow, startX, ref x, ref y, color);
            }
        }

        private static void InitStartingParams(Form form, out int panelSize, out int margin, out int maxPerRow, out int startX, out int x, out int y)
        {
            panelSize = 30;
            margin = 8;
            maxPerRow = 6;

            // Calculate the starting X position for right alignment
            startX = form.ClientSize.Width - (panelSize + margin) * maxPerRow - 30;
            x = startX;
            y = 150;
            // Initial Y position of the color squares
        }

        private void AddColorSquare(Form form, int panelSize, int margin, int maxPerRow, int startX, ref int x, ref int y, Color color)
        {
            Label colorLabel = new Label
            {
                BackColor = color,
                Size = new Size(panelSize, panelSize),
                Location = new Point(x, y),
                BorderStyle = BorderStyle.FixedSingle,
                AccessibleName = "ColorLabel"
            };

            colorLabel.Click += (sender, e) =>
            {
                SelectedBrashingMode(sender);
            };

            form.Controls.Add(colorLabel);

            x += panelSize + margin;

            if ((x - startX) / (panelSize + margin) >= maxPerRow)
            {
                x = startX; // Reset x to the start of the row
                y += panelSize + margin; // Move down to the next row
            }
        }

        private static void CheckIfToManyAndWriteNote(Form form, int panelSize, int x, int y, int counter)
        {
            // Add "more colors" label or panel
            Label moreColorsLabel = new Label
            {
                Text = "More Colors...",
                Size = new Size(panelSize, panelSize),
                Location = new Point(x, y),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.LightGray // Optional: set a background color for visibility
            };
            form.Controls.Add(moreColorsLabel);
        }

        private void AddBrushingLabelField(Form form, int startX, int y)
        {
            // Label for the NumericUpDown to explain what it is for
            Label brushSizeLabel = new Label
            {
                Text = "Brush Size:",
                Location = new Point(startX, y - 60),
                Width = 70,
                TextAlign = ContentAlignment.MiddleRight
            };
            form.Controls.Add(brushSizeLabel);

            // Create and configure the NumericUpDown control for brush size
            NumericUpDown brushSizeUpDown = new NumericUpDown
            {
                Location = new Point(startX, y - 30), // Positioned above the color squares
                Width = 100,
                Minimum = 1,
                Maximum = 100,
                Value = 10 // Default brush size
            };
            form.Controls.Add(brushSizeUpDown);

            // Event handler for changing brush size
            brushSizeUpDown.ValueChanged += (sender, e) =>
            {
                action.BrushSize = (int)brushSizeUpDown.Value;
            };
        }

        private void AddColorSimilarity(Form form, int startX, int y)
        {
            // Label for the NumericUpDown to explain what it is for
            Label ColorSimilarityLabel = new Label
            {
                Text = "Color Similarity:",
                Location = new Point(startX + 100, y - 60),
                Width = 90,
                TextAlign = ContentAlignment.MiddleRight
            };
            form.Controls.Add(ColorSimilarityLabel);

            // Create and configure the NumericUpDown control for brush size
            NumericUpDown ColorSimiaritySizeUpDown = new NumericUpDown
            {
                Location = new Point(startX + 130, y - 30), // Positioned above the color squares
                Width = 100,
                Minimum = 1,
                Maximum = 100,
                Value = 10
            };
            form.Controls.Add(ColorSimiaritySizeUpDown);

            // Event handler for changing brush size
            ColorSimiaritySizeUpDown.ValueChanged += (sender, e) =>
            {
                action.PixelDiff = (double)ColorSimiaritySizeUpDown.Value;
            };
        }

        private void ClearColorPanels(Form form)
        {
            // Remove all panels previously added to the form
            for (int i = form.Controls.Count - 1; i >= 0; i--)
            {
                bool remove = false;

                if (form.Controls[i] is Label && form.Controls[i].AccessibleName == "ColorLabel")
                {
                    remove = true;
                }
                else if (form.Controls[i] is Label && form.Controls[i].Text.Equals("More Colors..."))
                {
                    remove = true;
                }

                if (remove)
                {
                    form.Controls.RemoveAt(i);
                }
            }
        }

        private void SelectedBrashingMode(object sender)
        {
            Label clickedLabel = sender as Label;

            action.DrawingColor = clickedLabel.BackColor;
            DrawingColor = clickedLabel.BackColor;
            BrushSize = action.BrushSize;

            action.IsDrawingModActive = true;
            //action.dra = true;


            acceptbtn.Visible = true;
            rejectbtn.Visible = true;

            MessageBox.Show($"Drawing, Color selected: {clickedLabel.BackColor}");
        }

        public void HideMenu(Form form)
        {
            ClearColorPanels(form);
        }
    }
}
