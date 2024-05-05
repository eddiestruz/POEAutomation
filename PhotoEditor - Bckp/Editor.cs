using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ImageProcessing;
using PhotoEditor.Abstraction;
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace PhotoEditor
{
    public partial class Editor : Form
    {
        IAction action;
        ColorService colorService;

        int currentZoomSize = 1;

        int scrolX;
        int scrolY;

        public Editor()
        {
            InitializeComponent();

            SetObjectsSizesAndLocations();

            colorService = new ColorService();

            action = new ClearSpecificColor(colorService, this.Width, this.Height);

            initTrackBar();
        }

        private void SetObjectsSizesAndLocations()
        {
            this.AutoScroll = true;
            // Set the virtual size of the form (larger than the screen)
            this.AutoScrollMinSize = new Size(2000, 1500);
            // Optional: Set the start position of the form
            this.StartPosition = FormStartPosition.CenterScreen;
            // Set a basic size for the form window (not the scrollable area)
            this.ClientSize = new Size(800, 600);

            this.WindowState = FormWindowState.Maximized; // Maximize the form
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None; // Remove the border
            this.Bounds = Screen.PrimaryScreen.Bounds; // Make the form cover the entire screen

            int buttonX = (Screen.PrimaryScreen.Bounds.Width - this.button1.Width) / 2; // Center horizontally
            int buttonY = Screen.PrimaryScreen.Bounds.Height - this.button1.Height - 10; // 10 pixels above the screen bottom

            this.MousePoss.Location = new Point(100, buttonY + 5);
            this.button1.Location = new Point(250, buttonY);
            this.UploadObject.Location = new Point(350, buttonY);

            int startingPoss = buttonX - 100;
            this.ClearSelection.Location = new Point(startingPoss, buttonY);
            startingPoss += 100;
            this.ClearObject.Location = new Point(startingPoss, buttonY);
            startingPoss += 100;
            this.GetBackOrgPart.Location = new Point(startingPoss, buttonY);
            startingPoss += 350;
            this.Undo.Location = new Point(startingPoss, buttonY);
            startingPoss += 150;
            this.Accept.Location = new Point(startingPoss, buttonY);
            startingPoss += 50;
            this.Reject.Location = new Point(startingPoss, buttonY);
            startingPoss += 150;
            this.trackBar1.Location = new Point(startingPoss, buttonY);
        }

        private void DisplayColorSquares()
        {
            int panelSize = 50; // Size of each color square
            int margin = 10; // Margin between squares
            int maxPerRow = 8; // Maximum number of panels per row

            // Calculate the starting X position for right alignment
            int startX = this.ClientSize.Width - (panelSize + margin) * maxPerRow;
            int x = startX;
            int y = 10; // Initial Y position of the color squares

            ClearColorPanels();

            int counter = 0;
            foreach (Color color in action.SelectedColors)
            {
                counter++;
                if (counter > 48)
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
                    this.Controls.Add(moreColorsLabel);
                    break; // Exit the loop after adding the "more colors" label
                }

                Panel colorPanel = new Panel
                {
                    BackColor = color,
                    Size = new Size(panelSize, panelSize),
                    Location = new Point(x, y)
                };

                this.Controls.Add(colorPanel);

                // Update x to position the next square
                x += panelSize + margin;

                // Check if the row is full
                if ((x - startX) / (panelSize + margin) >= maxPerRow)
                {
                    x = startX; // Reset x to the start of the row
                    y += panelSize + margin; // Move down to the next row
                }
            }
        }

        private void ClearColorPanels()
        {
            // Remove all panels previously added to the form
            for (int i = this.Controls.Count - 1; i >= 0; i--)
            {
                bool remove = false;

                if (this.Controls[i] is Panel)
                {
                    remove = true;
                }
                else if (this.Controls[i] is Label && this.Controls[i].Text.Equals("More Colors..."))
                {
                    remove = true;
                }

                if (remove)
                {
                    this.Controls.RemoveAt(i);
                }
            }
        }

        private void Upload_Click(object sender, EventArgs e)
        {
            action.LoadImage(this.CreateGraphics());
        }

        private void Editor_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                action.CreateSelection(e);
            }

            if (e.Button == MouseButtons.Right)
            {
                action.CreateColorsSelection(e);
                //DisplayColorSquares();
            }
        }

        private void Editor_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                action.FinalizeSelection(this.CreateGraphics(), e);

            if (e.Button == MouseButtons.Right)
            {
                action.FinalizeColorSelection(this.CreateGraphics(), e);
                DisplayColorSquares();
            }
        }

        private void Editor_MouseMove(object sender, MouseEventArgs e)
        {
            DisplayLabel(e.X,e.Y);

            action.OnMove(this.CreateGraphics(), e);
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            action.RestartPoints();
        }

        private void ClearObject_Click(object sender, EventArgs e)
        {
            action.Clear(this.CreateGraphics());
            DisplayColorSquares();
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            action.RestartPoints();

            colorService.DisposeImage();
            action.LoadAndDrawImage(this.CreateGraphics(), $@"{colorService.persistingPath}\ImgPrev.jpg");

            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);
            colorService.DisposeImage();

            action.LoadAndDrawImage(this.CreateGraphics(), $@"{colorService.persistingPath}\ImgAfter.jpg");
        }

        private void GetBackOrgPart_Click(object sender, EventArgs e)
        {
            action.GetBackOrgPart(this.CreateGraphics());
        }

        private void UploadObject_Click(object sender, EventArgs e)
        {
            action.LoadImageObject(this.CreateGraphics());
            this.Accept.Visible = true;
            this.Reject.Visible = true;
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            action.SetOjectOnImage(CreateGraphics());
            this.Accept.Visible = false;
            this.Reject.Visible = false;
        }

        private void Reject_Click(object sender, EventArgs e)
        {
            this.Accept.Visible = false;
            this.Reject.Visible = false;

            Undo_Click(sender, e);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (trackBar1.Value != 0)
            {
                colorService.image = (Bitmap)ZoomPicture(colorService.image, new Size(trackBar1.Value, trackBar1.Value));
                if (colorService.imageObject.Image != null)
                {
                    colorService.imageObject.Image = (Bitmap)ZoomPicture(colorService.imageObject.Image, new Size(trackBar1.Value, trackBar1.Value));
                }

            }

            var graphics = this.CreateGraphics();
            graphics.Clear(SystemColors.Control);
            action.RefreshScreen(graphics);
        }

        private void initTrackBar()
        {
            trackBar1.Minimum = 1;
            trackBar1.Maximum = 6;

            trackBar1.SmallChange = 1;
            trackBar1.LargeChange = 1;

            trackBar1.UseWaitCursor = false;
            this.DoubleBuffered = true;

            action.RefreshScreen(CreateGraphics());
        }

        private Image ZoomPicture(Image img, Size size)
        {
            //int newWidth = img.Width * size.Width < Screen.PrimaryScreen.Bounds.Width ? img.Width * size.Width : Screen.PrimaryScreen.Bounds.Width;
            //int newHeight = img.Height * size.Height < Screen.PrimaryScreen.Bounds.Height ? img.Height * size.Height : Screen.PrimaryScreen.Bounds.Height;
            int newWidth = img.Width * size.Width / currentZoomSize;
            int newHeight = img.Height * size.Height / currentZoomSize;

            this.Width = newWidth + 10;
            this.Height = newHeight + 10;

            var bm = new Bitmap(img, Convert.ToInt32(newWidth), Convert.ToInt32(newHeight));

            Graphics gpu = Graphics.FromImage(bm);
            gpu.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            currentZoomSize = size.Width;
            this.AutoScrollMinSize = new Size(2000 * currentZoomSize, 1500 * currentZoomSize);

            return bm;
        }

        private void Editor_Scroll(object sender, ScrollEventArgs e)
        {
            scrolX = this.AutoScrollPosition.X;
            scrolY = this.AutoScrollPosition.Y;

            Console.WriteLine(this.Width + (-2 * scrolX));
            action.SourceRect = new Rectangle(-2 * scrolX, -1 * scrolY, this.Width + (-2 * scrolX), this.Height + (-1 * scrolY));
            action.RefreshScreen(CreateGraphics());
            //Invalidate();
        }

        private void DisplayLabel(int X, int Y)
        {
            string txt = string.Empty;

            if (action.SelectedPoints != null)
            {
                txt = $"sPoints={action.SelectedPoints.Count}";
            }

            MousePoss.Text = $"X: {X} Y: {Y} (sx:{scrolX},sy:{scrolY})\n{txt}";
        }

    }
}
