using PhotoEditor.Abstraction;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class CilinderRotateHandler
    {
        public int prevValue;
        public int ContrastDetla;

        private readonly IAction action;
        private Button acceptBtn;
        private Button rejectBtn;

        private TrackBar rotationSlider;
        private Label rotateLabel;
        private Panel previewPanel;
        private TextBox rotateTextBox;

        private ColorService colorService;
        private ScreenHandler screenHandler;

        public int VerticalDelta;
        public int HorizontalDelta;

        private TrackBar rotateVerticalSlider;
        private TrackBar rotateHorizontalSlider;

        private Label rotateVerticalLabel;
        private Label rotateHorizontalLabel;

        public CilinderRotateHandler(ScreenHandler screenHandler, ColorService colorService, IAction action)
        {
            this.colorService = colorService;
            this.screenHandler = screenHandler;
            this.action = action;

            prevValue = 0;
            ContrastDetla = 0;
        }

        public void DisplayMenu(Form form, Button acceptBtn, Button rejectBtn)
        {
            // שמירת מקור אמיתי (קריטי!)
            colorService.orgImagePixels =
                (Color[,])colorService.imagePixels.Clone();

            this.acceptBtn = acceptBtn;
            this.rejectBtn = rejectBtn;

            int sliderX = 1650;
            int previewWidth = 200;

            // ===== Rotate UP / DOWN =====
            rotateVerticalLabel = new Label
            {
                Text = "Rotate UP / DOWN: 0",
                Location = new Point(sliderX, 260),
                AutoSize = true
            };

            rotateVerticalSlider = new TrackBar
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
            rotateVerticalSlider.Scroll += RotateVerticalSlider_Scroll;

            // ===== Rotate LEFT / RIGHT =====
            rotateHorizontalLabel = new Label
            {
                Text = "Rotate LEFT / RIGHT: 0",
                Location = new Point(sliderX, 420),
                AutoSize = true
            };

            rotateHorizontalSlider = new TrackBar
            {
                Minimum = -255,
                Maximum = 255,
                Value = 0,
                TickFrequency = 60,
                SmallChange = 20,
                LargeChange = 60,
                Width = previewWidth,
                Location = new Point(sliderX, 450)
            };
            rotateHorizontalSlider.Scroll += RotateHorizontalSlider_Scroll;

            // ===== Add Controls =====
            form.Controls.Add(rotateVerticalLabel);
            form.Controls.Add(rotateVerticalSlider);
            form.Controls.Add(rotateHorizontalLabel);
            form.Controls.Add(rotateHorizontalSlider);

            rotateVerticalLabel.BringToFront();
            rotateVerticalSlider.BringToFront();
            rotateHorizontalLabel.BringToFront();
            rotateHorizontalSlider.BringToFront();

            ShowMenu();
        }

        private void ApplyRotation()
        {
            const float MAX_ANGLE = 80f;

            float verticalAngle = (VerticalDelta / 255f) * MAX_ANGLE;
            float horizontalAngle = (HorizontalDelta / 255f) * MAX_ANGLE;

            // תמיד מהמקור
            Color[,] pixels = colorService.orgImagePixels;

            if (Math.Abs(verticalAngle) > 0.01f)
                pixels = colorService.RotatePerspectiveVertical(pixels, verticalAngle);

            if (Math.Abs(horizontalAngle) > 0.01f)
                pixels = colorService.RotatePerspectiveHorizontal(pixels, horizontalAngle);

            colorService.imagePixels = pixels;
            colorService.image = colorService.CreateBitmapFromPixels(pixels);

            screenHandler.SetImage(colorService.image);
            screenHandler.Controls.Screen.Invalidate();

            ReloadImage();
        }


        public void HideMenu()
        {
            if (rotationSlider != null) rotationSlider.Visible = false;
            if (rotateLabel != null) rotateLabel.Visible = false;
            if (previewPanel != null) previewPanel.Visible = false;
            if (rotateTextBox != null) rotateTextBox.Visible = false;
        }

        public void ShowMenu()
        {
            if (rotationSlider != null) rotationSlider.Visible = true;
            if (rotateLabel != null) rotateLabel.Visible = true;
            if (previewPanel != null) previewPanel.Visible = true;
            if (rotateTextBox != null) rotateTextBox.Visible = true;
        }

        private void RotationTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (int.TryParse(rotateTextBox.Text, out int value))
                {
                    value = Clamp(value, -255, 255);

                    if (value != ContrastDetla)
                    {
                        rotationSlider.Value = value;
                        rotateLabel.Text = $"Contrast: {ContrastDetla}";
                        UpdatePreviewGradient(ContrastDetla);
                    }
                }

                prevValue = ContrastDetla;
                ContrastDetla = rotationSlider.Value;

                RotateImage();

                e.SuppressKeyPress = true;
            }
        }

        private void RotateImage()
        {
            const float MAX_ANGLE = 80f;
            float angle = (ContrastDetla / 100f) * MAX_ANGLE;

            colorService.imagePixels = colorService.RotatePerspectiveVertical(colorService.orgImagePixels, angle);

            colorService.image =
                colorService.CreateBitmapFromPixels(colorService.imagePixels);

            ReloadImage();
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


        private void RotateVerticalSlider_Scroll(object sender, EventArgs e)
        {
            VerticalDelta = rotateVerticalSlider.Value;
            rotateVerticalLabel.Text = $"Rotate UD: {VerticalDelta}";
            ApplyRotation();
        }

        private void RotateHorizontalSlider_Scroll(object sender, EventArgs e)
        {
            HorizontalDelta = rotateHorizontalSlider.Value;
            rotateHorizontalLabel.Text = $"Rotate LR: {HorizontalDelta}";
            ApplyRotation();
        }
    }
}
