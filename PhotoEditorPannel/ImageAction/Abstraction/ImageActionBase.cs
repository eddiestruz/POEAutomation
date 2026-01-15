using PhotoEditor.Abstraction.RectDrawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace PhotoEditor.Abstraction
{
    internal abstract class ImageActionBase : IAction
    {
        protected ColorService colorService;

        public Rectangle SourceRect { get; set; }
        public double PixelDiff { get; set; }

        public abstract void Accept();
        public abstract List<Color> SelectedColors { get; }

        public abstract List<ColorPoint> SelectedPoints { get; }
        public Image Image { get => colorService.image; }
        public int ZoomMultiplier { get; set; }
        public bool IsDrawingModActive { get; set; }
        public Color DrawingColor { get; set; }
        public int BrushSize { get; set; }

        public abstract void SetOjectOnImage();
        public abstract void Clear();
        public abstract void SetPointsSelection(Point point);
        public abstract void CreateColorsSelection(Point point);
        public abstract void FinalizeSelection(Point point, List<ColorPoint> points = null);
        public abstract void FinalizeColorSelection(Point startPoint, Point endPoint);
        public abstract void OnMove(Graphics graphics, MouseEventArgs e, Point point);
        public abstract void RestartPoints();
        public abstract void GetBackOrgPart();
        public abstract void GetBackObjOrgPart();

        protected ImageActionBase(ColorService colorService)
        {
            ZoomMultiplier = 1;
            this.colorService = colorService;
            PixelDiff = 10;
        }

        public void LoadAndDrawImage(string path)
        {
            colorService.LoadImage(path);
            colorService.image = (Bitmap)ResizeImage(colorService.image);
        }

        private Image ResizeImage(Image img)
        {
            int newWidth = img.Width * ZoomMultiplier;
            int newHeight = img.Height * ZoomMultiplier;

            var bm = new Bitmap(img, Convert.ToInt32(newWidth), Convert.ToInt32(newHeight));

            Graphics gpu = Graphics.FromImage(bm);
            gpu.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            img.Dispose();
            return bm;
        }

        public abstract void UpdatePixels();
        public abstract void SetSelectedColor(Point point);
        public abstract void BringToFront();
    }
}
