using System.Drawing.Imaging;
using System.Drawing;
using System.Windows.Forms;
using ImageProcessing;
using PhotoEditor.Abstraction;
using System;

namespace PhotoEditor
{
    public class FileService
    {
        ScreenHandler ScreenHandler;
        ColorService colorService;
        IAction action;

        public FileService(ScreenHandler ScreenHandler, ColorService colorService, IAction action)
        {
            this.ScreenHandler = ScreenHandler;
            this.colorService = colorService;
            this.action = action;
        }

        public void LoadImageDialog()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                //openFileDialog.Filter = "Image Files(*.jpg;*.jpeg;*.gif;*.bmp;*.png)|*.jpg;*.jpeg;*.gif;*.bmp;*.png";
                openFileDialog.Title = "Select an Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadImage(openFileDialog.FileName);
                    colorService.LoadOrgImagePixels(openFileDialog.FileName);
                }
            }
        }

        public void LoadImageObjectDialog()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            //dialog.Filter = "Image Files(*.BMP;*.JPG;*.GIF;*.PNG)|*.BMP;*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                colorService.LoadImageObject(dialog.FileName);
                ScreenHandler.SetObjectImage(colorService.imageObject.Image);
            }

            ScreenHandler.Controls.AcceptBtn.Visible = true;
            ScreenHandler.Controls.RejectBtn.Visible = true;
        }

        public void SaveImageWithDrawings()
        {
            if (ScreenHandler.backBuffer == null)
            {
                MessageBox.Show("No image to save.");
                return;
            }

            float zoom = ScreenHandler.currentZoom;
            int originalWidth = (int)(ScreenHandler.backBuffer.Width / zoom);
            int originalHeight = (int)(ScreenHandler.backBuffer.Height / zoom);

            var h = colorService.imagePixels.GetLength(0);
            var w = colorService.imagePixels.GetLength(1);
            using (var bitmap = new Bitmap(w, h))
            using (var g = Graphics.FromImage(bitmap))
            {
                //g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                //g.DrawImageUnscaled(ScreenHandler.backBuffer, 0, 0);
                //g.DrawImageUnscaled(ScreenHandler.screenDrawer.DrawingLayer, 0, 0);

                g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                g.DrawImage(ScreenHandler.backBuffer, new Rectangle(0, 0, originalWidth, originalHeight));
                g.DrawImage(ScreenHandler.screenDrawer.DrawingLayer, new Rectangle(0, 0, originalWidth, originalHeight));

                //var bitmap2 = DarkenImage(bitmap);
                //bitmap2.Save(@"C:\Users\Eddie\Downloads\New folder\3.jpg", ImageFormat.Png);

                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Title = "Save Image";
                    saveFileDialog.Filter = "PNG Image|*.png|JPEG Image|*.jpg|BMP Image|*.bmp";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Save the combined image to file
                        ImageFormat format = ImageFormat.Png;
                        switch (saveFileDialog.FilterIndex)
                        {
                            case 2:
                                format = ImageFormat.Jpeg;
                                break;
                            case 3:
                                format = ImageFormat.Bmp;
                                break;
                        }
                        bitmap.Save(saveFileDialog.FileName, format);
                    }
                }
            }
        }

        public static Bitmap DarkenImage(Bitmap originalImage, int darkenAmount = 30)
        {
            Bitmap darkenedImage = new Bitmap(originalImage.Width, originalImage.Height);

            for (int y = 0; y < originalImage.Height; y++)
            {
                for (int x = 0; x < originalImage.Width; x++)
                {
                    Color originalColor = originalImage.GetPixel(x, y);

                    int r = Math.Max(0, originalColor.R - darkenAmount);
                    int g = Math.Max(0, originalColor.G - darkenAmount);
                    int b = Math.Max(0, originalColor.B - darkenAmount);

                    Color darkenedColor = Color.FromArgb(originalColor.A, r, g, b);
                    darkenedImage.SetPixel(x, y, darkenedColor);
                }
            }

            return darkenedImage;
        }

        public void LoadImage(string filepath)
        {
            colorService.LoadImage(filepath);
            RefreshScreen();
        }

        public void RefreshScreen()
        {
            ScreenHandler.SetImage(colorService.image);
            ScreenHandler.SetupBackBuffer();
            ScreenHandler.SetZoom();
            ScreenHandler.ScreenZoomTranslator.UpdateScrollBars();
            ScreenHandler.Controls.Screen.Invalidate();
        }

        public void ReloadBackupImage()
        {
            colorService.DisposeImage();
            action.LoadAndDrawImage($@"{colorService.persistingPath}\ImgPrev.jpg");

            colorService.DisposeImage();
            ImageAnalyzer.SaveImage($@"{colorService.persistingPath}\ImgAfter.jpg", colorService.imagePixels);

            colorService.DisposeImage();
            action.LoadAndDrawImage($@"{colorService.persistingPath}\ImgAfter.jpg");
        }
    }
}
