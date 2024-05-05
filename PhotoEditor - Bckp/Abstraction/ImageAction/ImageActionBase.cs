using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoEditor.Abstraction
{
    internal abstract class ImageActionBase : IAction
    {
        protected ColorService colorService;

        public Rectangle SourceRect { get; set; }

        public abstract List<Color> SelectedColors { get; }

        public abstract List<Point> SelectedPoints { get; }

        public abstract void SetOjectOnImage(Graphics graphics);
        public abstract void Clear(Graphics graphics);
        public abstract void CreateSelection(MouseEventArgs e);
        public abstract void CreateColorsSelection(MouseEventArgs e);
        public abstract void FinalizeSelection(Graphics graphics, MouseEventArgs e);
        public abstract void FinalizeColorSelection(Graphics graphics, MouseEventArgs e);
        public abstract void OnMove(Graphics graphics, MouseEventArgs e);
        public abstract void RestartPoints();
        public abstract void GetBackOrgPart(Graphics graphics);

        protected ImageActionBase(ColorService colorService)
        {
            SourceRect = new Rectangle(0, 0, 1920, 1080);
            this.colorService = colorService;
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
                    Rectangle rectangle = new Rectangle(0, 0, colorService.imageObject.Image.Width, colorService.imageObject.Image.Height);
                    graphics.DrawImage(colorService.imageObject.Image, rectangle);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadAndDrawImage(Graphics graphics, string path)
        {
            colorService.LoadImage(path);
            DrawImage(graphics, colorService.image, SourceRect);
        }

        //public void DrawImage(Graphics graphics, Bitmap image)
        //{
        //    DrawImage(graphics, image, image.Width, image.Height);
        //}

        public void DrawImage(Graphics graphics, Bitmap image, Rectangle sourceRect)
        {
            var destRect = new Rectangle(0, 0, 1920, 1080);

            //graphics.DrawImage(image, rectangle);
            graphics.DrawImage(image, destRect, sourceRect, GraphicsUnit.Pixel);
        }

        public void DrawImage2(Graphics graphics, Bitmap image, Rectangle rectangle)
        {
            graphics.DrawImage(image, rectangle);
        }

        public abstract void RefreshScreen(Graphics graphics);
    }
}
