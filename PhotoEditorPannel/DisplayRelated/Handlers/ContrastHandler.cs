using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class ContrastHandler
    {
        public int prevValue;
        public int ContrastDetla;

        private readonly IAction action;
        private Button acceptBtn;
        private Button rejectBtn;

        private TrackBar contrastSlider;
        private Label contrastLabel;
        private Panel previewPanel;
        private TextBox contrastTextBox;

        private ColorService colorService;
        private ScreenHandler screenHandler;


        public ContrastHandler(ScreenHandler screenHandler, ColorService colorService, IAction action)
        {
            this.colorService = colorService;
            this.screenHandler = screenHandler;
            this.action = action;

            prevValue = 0;
            ContrastDetla = 0;
        }

        public void DisplayMenu(Form form, Button acceptBtn, Button rejectBtn)
        {
            colorService.tempPixels = (Color[,])colorService.imagePixels.Clone();

            this.acceptBtn = acceptBtn;
            this.rejectBtn = rejectBtn;
            int sliderX = 1650;
            int previewWidth = 200;

            contrastSlider = new TrackBar
            {
                Minimum = -255,
                Maximum = 255,
                Value = 0,
                TickFrequency = 60,
                SmallChange = 20,
                LargeChange = 60,
                Width = previewWidth,
                Location = new Point(sliderX, 300)
            };
            contrastSlider.Scroll += ContrastSlider_Scroll;

            contrastLabel = new Label
            {
                Text = "Contrast: 0",
                Location = new Point(sliderX, 260),
                AutoSize = true
            };

            previewPanel = new Panel
            {
                Size = new Size(previewWidth, 30),
                Location = new Point(sliderX, 340),
                BorderStyle = BorderStyle.FixedSingle
            };

            contrastTextBox = new TextBox
            {
                Location = new Point(sliderX, 380),
                Width = previewWidth,
                Text = "0"
            };
            contrastTextBox.KeyDown += ContrastTextBox_KeyDown;

            contrastTextBox.BringToFront();

            form.Controls.Add(contrastSlider);
            form.Controls.Add(contrastLabel);
            form.Controls.Add(previewPanel);
            form.Controls.Add(contrastTextBox);

            contrastSlider.BringToFront();
            contrastLabel.BringToFront();
            previewPanel.BringToFront();
            UpdatePreviewGradient(0);

            ShowMenu();
        }

        private void ContrastSlider_Scroll(object sender, EventArgs e)
        {
            prevValue = ContrastDetla;
            ContrastDetla = contrastSlider.Value;
            contrastLabel.Text = $"Contrast: {ContrastDetla}";
            UpdatePreviewGradient(ContrastDetla);

            colorService.ChangeContrast(ContrastDetla);
            ReloadImage();
        }

        public void HideMenu()
        {
            if (contrastSlider != null) contrastSlider.Visible = false;
            if (contrastLabel != null) contrastLabel.Visible = false;
            if (previewPanel != null) previewPanel.Visible = false;
            if (contrastTextBox != null) contrastTextBox.Visible = false;
        }

        public void ShowMenu()
        {
            if (contrastSlider != null) contrastSlider.Visible = true;
            if (contrastLabel != null) contrastLabel.Visible = true;
            if (previewPanel != null) previewPanel.Visible = true;
            if (contrastTextBox != null) contrastTextBox.Visible = true;
        }

        private void ContrastTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(contrastTextBox.Text, out int value))
                {
                    value = Clamp(value, -255, 255);

                    if (value != ContrastDetla)
                    {
                        contrastSlider.Value = value;
                        contrastLabel.Text = $"Contrast: {ContrastDetla}";
                        UpdatePreviewGradient(ContrastDetla);
                    }
                }

                prevValue = ContrastDetla;
                ContrastDetla = contrastSlider.Value;

                colorService.ChangeContrast(ContrastDetla);
                ReloadImage();

                e.SuppressKeyPress = true;
            }
        }

        private void UpdatePreviewGradient(int offset)
        {
            Bitmap gradient = new Bitmap(previewPanel.Width, previewPanel.Height);
            using (Graphics g = Graphics.FromImage(gradient))
            {
                for (int x = 0; x < gradient.Width; x++)
                {
                    int baseColor = (int)(255 * x / (float)gradient.Width);
                    int adjusted = Clamp(baseColor + offset, 0, 255);
                    Color color = Color.FromArgb(adjusted, adjusted, adjusted);
                    using (Pen pen = new Pen(color))
                    {
                        g.DrawLine(pen, x, 0, x, gradient.Height);
                    }
                }
            }

            previewPanel.BackgroundImage = gradient;
        }

        private int Clamp(int value, int min, int max) => Math.Min(max, Math.Max(min, value));

        private void ReloadImage()
        {
            var filePath = $@"{colorService.persistingPath}\ImgAfter.jpg";

            colorService.SaveImage(filePath);
            colorService.LoadImage(filePath);
            screenHandler.SetImage(colorService.image);
            screenHandler.SetupBackBuffer();
            screenHandler.SetZoom();
            screenHandler.ScreenZoomTranslator.UpdateScrollBars();
            screenHandler.Controls.Screen.Invalidate();
        }
    }
}
