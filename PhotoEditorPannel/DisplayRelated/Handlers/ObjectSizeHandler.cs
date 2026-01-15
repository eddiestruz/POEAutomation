using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class ObjectSizeHandler
    {
        public int prevValue;
        public int ContrastDetla;

        private readonly IAction action;
        private Button acceptBtn;
        private Button rejectBtn;

        private TrackBar sizeSlider;
        private Label contrastLabel;
        private Panel previewPanel;
        private TextBox contrastTextBox;

        private ColorService colorService;
        private ScreenHandler screenHandler;


        public ObjectSizeHandler(ScreenHandler screenHandler, ColorService colorService, IAction action)
        {
            this.colorService = colorService;
            this.screenHandler = screenHandler;
            this.action = action;

            prevValue = 0;
            ContrastDetla = 0;
        }

        public void DisplayMenu(Form form, Button acceptBtn, Button rejectBtn)
        {
            colorService.tempPixels = (Color[,])colorService.imageObject.ImagePixels.Clone();
            colorService.imageObject.OriginalPixels = (Color[,])colorService.imageObject.ImagePixels.Clone();

            this.acceptBtn = acceptBtn;
            this.rejectBtn = rejectBtn;
            int sliderX = 1650;
            int previewWidth = 200;

            sizeSlider = new TrackBar
            {
                Minimum = 0,
                Maximum = 200,
                Value = 100,
                TickFrequency = 10,
                SmallChange = 10,
                LargeChange = 20,
                Width = previewWidth,
                Location = new Point(sliderX, 300)
            };
            sizeSlider.Scroll += SizeSlider_Scroll;

            contrastLabel = new Label
            {
                Text = "Object Size: 100",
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
                Text = "100"
            };
            //contrastTextBox.KeyDown += ContrastTextBox_KeyDown;

            contrastTextBox.BringToFront();

            form.Controls.Add(sizeSlider);
            form.Controls.Add(contrastLabel);
            form.Controls.Add(previewPanel);
            form.Controls.Add(contrastTextBox);

            sizeSlider.BringToFront();
            contrastLabel.BringToFront();
            previewPanel.BringToFront();
            UpdatePreviewGradient(0);

            ShowMenu();
        }

        private void SizeSlider_Scroll(object sender, EventArgs e)
        {
            prevValue = ContrastDetla;
            ContrastDetla = sizeSlider.Value;
            contrastLabel.Text = $"Size: {ContrastDetla}";
            UpdatePreviewGradient(ContrastDetla);

            var mul = (double)ContrastDetla/100;

            colorService.imageObject.ImagePixels = colorService.ResizeImagePixels(colorService.imageObject.OriginalPixels, mul);

            colorService.imageObject.Image = colorService.CreateBitmapFromPixels(colorService.imageObject.ImagePixels);
            screenHandler.SetObjectImage(colorService.imageObject.Image);
        }

        public void HideMenu()
        {
            if (sizeSlider != null) sizeSlider.Visible = false;
            if (contrastLabel != null) contrastLabel.Visible = false;
            if (previewPanel != null) previewPanel.Visible = false;
            if (contrastTextBox != null) contrastTextBox.Visible = false;
        }

        public void ShowMenu()
        {
            if (sizeSlider != null) sizeSlider.Visible = true;
            if (contrastLabel != null) contrastLabel.Visible = true;
            if (previewPanel != null) previewPanel.Visible = true;
            if (contrastTextBox != null) contrastTextBox.Visible = true;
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
