using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoEditor.Abstraction
{
    internal abstract class ImageActionBase : IAction
    {
        protected ColorService colorService;

        public Rectangle SourceRect { get; set; }
        public double PixelDiff { get; set; }

        public abstract void Accept(Graphics graphics, Point scrollingPoint);
        public abstract List<Color> SelectedColors { get; }

        public abstract List<ColorPoint> SelectedPoints { get; }
        public System.Drawing.Image Image { get => colorService.image; }
        public int ZoomMultiplier { get; set; }
        public bool IsDrawing { get; set; }
        public Color DrawingColor { get; set; }
        public int BrushSize { get; set; }

        public abstract void SetOjectOnImage(Graphics graphics);
        public abstract void Clear(Graphics graphics, Point scrollingPoint);
        public abstract void CreateSelection(MouseEventArgs e, Point scrollAddon);
        public abstract void CreateColorsSelection(MouseEventArgs e, Point scrollAddon);
        public abstract void FinalizeSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        public abstract void FinalizeColorSelection(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        public abstract void OnMove(Graphics graphics, MouseEventArgs e, Point scrollAddon);
        public abstract void OnKeyDown(Graphics graphics, KeyEventArgs e, Point scrollAddon);

        public abstract void RestartPoints();
        public abstract void GetBackOrgPart(Graphics graphics, Point scrollAddon);

        protected ImageActionBase(ColorService colorService)
        {
            ZoomMultiplier = 1;
            //SourceRect = new Rectangle(0, 0, 1920, 1080);
            this.colorService = colorService;
            PixelDiff = 10;
        }

        public void LoadImage(Graphics graphics)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Pen myPen = new Pen(Color.Red);

                    colorService.LoadImage(dialog.FileName);
                    colorService.LoadOrgImagePixels(dialog.FileName);

                    Rectangle rectangle = new Rectangle(0, 0, colorService.image.Width, colorService.image.Height);
                    graphics.DrawImage(colorService.image, rectangle);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadImageObject(Graphics graphics)
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Filter = "Image Files(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Pen myPen = new Pen(Color.Red);

                    colorService.LoadImageObject(dialog.FileName);
                    //Rectangle rectangle = new Rectangle(0, 0, colorService.imageObject.Image.Width, colorService.imageObject.Image.Height);
                    var sourceRect = new Rectangle(0, 0, colorService.imageObject.Image.Width, colorService.imageObject.Image.Height);
                    graphics.DrawImage(colorService.imageObject.Image, sourceRect);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadAndDrawImage(Graphics graphics, string path, Point scrollPoint)
        {
            colorService.LoadImage(path);
            colorService.image = (Bitmap)ResizeImage(colorService.image);
            DrawImage(graphics, colorService.image, SourceRect, scrollPoint);
        }

        private System.Drawing.Image ResizeImage(System.Drawing.Image img)
        {
            int newWidth = img.Width * ZoomMultiplier;
            int newHeight = img.Height * ZoomMultiplier;

            var bm = new Bitmap(img, Convert.ToInt32(newWidth), Convert.ToInt32(newHeight));

            Graphics gpu = Graphics.FromImage(bm);
            gpu.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            img.Dispose();
            return bm;
        }

        public void DrawImage(Graphics graphics, Bitmap image, Rectangle sourceRect, Point scrollPoint)
        {
            Point StartingPoint = new Point(-1 * scrollPoint.X * ZoomMultiplier, -1 * scrollPoint.Y * ZoomMultiplier);

            sourceRect = new Rectangle(StartingPoint, new Size(image.Width / ZoomMultiplier, image.Height / ZoomMultiplier));


            //Rectangle destRect = new Rectangle(new Point(0, 0), new Size(image.Width, image.Height));
            var size =  new Size(colorService.ScreenTargetWidth, colorService.ScreenTargetHeight);
            Rectangle destRect = new Rectangle(new Point(0, 0), size);

            graphics.DrawImage(image, destRect, sourceRect, GraphicsUnit.Pixel);
        }

        //public void DrawImage(Graphics graphics, Bitmap image, Rectangle sourceRect, Point scrollPoint)
        //{
        //    // Define the resolution of the destination screen or panel
        //    int screenWidth = 1344; //1920 - rightMargin;  // Adjust width to account for right margin
        //    int screenHeight = 756; // 1080 - bottomMargin;  // Adjust height to account for bottom margin

        //    // Calculate the starting point considering the scrolling
        //    Point sourceStartingPoint = new Point(-1 * scrollPoint.X, -1 * scrollPoint.Y);
        //    sourceRect = new Rectangle(sourceStartingPoint, new Size(image.Width / ZoomMultiplier, image.Height / ZoomMultiplier));

        //    // Calculate the best fit size for the image within the adjusted screen resolution
        //    float ratioX = (float)screenWidth / sourceRect.Width;
        //    float ratioY = (float)screenHeight / sourceRect.Height;
        //    float ratio = Math.Min(ratioX, ratioY);

        //    int destWidth = (int)(sourceRect.Width * ratio);
        //    int destHeight = (int)(sourceRect.Height * ratio);

        //    // Position the image in the top left corner, respecting the right and bottom margins
        //    Rectangle destRect = new Rectangle(0, 0, destWidth, destHeight);  // Adjust to position at top-left corner

        //    // Fill the background with black
        //    using (Brush blackBrush = new SolidBrush(Color.Black))
        //    {
        //        graphics.FillRectangle(blackBrush, 0, 0, 1920, 1080);  // Fill the full screen despite the margins
        //    }

        //    // Draw the image within the calculated destination rectangle
        //    graphics.DrawImage(image, destRect, sourceRect, GraphicsUnit.Pixel);
        //}

        public void DrawImageWithTransparency(Graphics graphics, Bitmap image, Rectangle rectangle)
        {
            // Define a color map to replace white with transparent
            ColorMap[] colorMap = new ColorMap[1];
            colorMap[0] = new ColorMap
            {
                OldColor = Color.White,  // Color to replace
                NewColor = Color.Transparent  // Replacement color
            };

            // Set up image attributes
            ImageAttributes attributes = new ImageAttributes();
            attributes.SetRemapTable(colorMap, ColorAdjustType.Bitmap);

            // Draw the image with the color map
            graphics.DrawImage(
                image,
                rectangle,
                0, 0, image.Width, image.Height,  // Source rectangle coordinates
                GraphicsUnit.Pixel,
                attributes);
        }

        public abstract void RefreshScreen(Graphics graphics, Point scrollingPoint);
    }
}
