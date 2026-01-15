using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace PhotoEditor
{
    public class ColorService
    {
        public bool FocusOnImageObject { get; set; }
        public Bitmap image { get; set; }
        public Color[,] imagePixels { get; set; }
        public Color[,] tempPixels { get; set; }

        public Color[,] orgImagePixels { get; set; }

        public ImageModel imageObject { get; set; }

        public int ScreenTargetWidth { get; set; }
        public int ScreenTargetHeight { get; set; }


        public string persistingPath = @"C:\Users\Eddie\Desktop\Project - Copy";

        public ColorService()
        {
            imageObject = new ImageModel();

            ScreenTargetWidth = 1632;
            ScreenTargetHeight = 918;
        }

        public void SaveImage(string filePath)
        {
            ImageAnalyzer.SaveImage(filePath, imagePixels);
        }

        public void LoadImage(string path)
        {
            image = ResizeAndFitImageToPanelScreen(path);
            imagePixels = ImageAnalyzer.GetImage(path);
        }

        public void LoadOrgImagePixels(string path)
        {
            orgImagePixels = ImageAnalyzer.GetImage(path);
        }

        public void LoadImageObject(string path)
        {
            FocusOnImageObject = true;

            imageObject.Image = new Bitmap(path);
            imageObject.ImagePixels = ImageAnalyzer.GetImage(path);
            imageObject.Rect = new Rectangle(imageObject.Possition, new Size(imageObject.Image.Width, imageObject.Image.Height));

        }

        public void DisposeImage()
        {
            if (image != null)
            {
                image.Dispose();
            }
        }

        public Color[,] RotatePerspectiveVertical(Color[,] src, float angleDegrees)
        {
            int h = src.GetLength(0);
            int w = src.GetLength(1);

            Color[,] dst = new Color[h, w];

            float angleRad = angleDegrees * (float)Math.PI / 180f;

            for (int y = 0; y < h; y++)
            {
                // 0..1 (top to bottom)
                float v = (float)y / (h - 1);

                // -1..1 (centered)
                float ny = (v - 0.5f) * 2f;

                // perspective factor
                float scale = 1f + ny * (float)Math.Tan(angleRad);

                // הגנה מקריסה
                scale = Math.Max(0.3f, scale);

                for (int x = 0; x < w; x++)
                {
                    // center X
                    float cx = x - w / 2f;

                    // inverse mapping
                    float srcXf = cx / scale + w / 2f;
                    int srcX = (int)srcXf;

                    if (srcX >= 0 && srcX < w)
                        dst[y, x] = src[y, srcX];
                    else
                        dst[y, x] = Color.Transparent;
                }
            }

            return dst;
        }

        public Color[,] RotatePerspectiveHorizontal(Color[,] src, float angleDegrees)
        {
            int h = src.GetLength(0);
            int w = src.GetLength(1);

            Color[,] dst = new Color[h, w];

            float angleRad = angleDegrees * (float)Math.PI / 180f;

            for (int x = 0; x < w; x++)
            {
                float u = (float)x / (w - 1);
                float nx = (u - 0.5f) * 2f;

                float scale = 1f + nx * (float)Math.Tan(angleRad);
                scale = Math.Max(0.3f, scale);

                for (int y = 0; y < h; y++)
                {
                    float cy = y - h / 2f;
                    float srcYf = cy / scale + h / 2f;
                    int srcY = (int)srcYf;

                    if (srcY >= 0 && srcY < h)
                        dst[y, x] = src[srcY, x];
                    else
                        dst[y, x] = Color.Transparent;
                }
            }

            return dst;
        }


        internal void ClearPixels(List<Color> colors, double pixelDiff, Dictionary<int, SelectedRow> selectedRows)
        {
            foreach (KeyValuePair<int, SelectedRow> row in selectedRows)
            {
                Color[,] NewImageRowPixels = new Color[1, row.Value.lastIndex - row.Value.startingIndex + 1];

                for (int j = row.Value.startingIndex; j <= row.Value.lastIndex && j < imagePixels.GetLength(1) - 1; j++)
                {
                    if (row.Key < imagePixels.GetLength(0))
                    {
                        NewImageRowPixels[0, j - row.Value.startingIndex] = imagePixels[row.Key, j];
                    }
                }

                ImageAnalyzer.ClearPixels(NewImageRowPixels, colors, pixelDiff);

                for (int j = 0; j < NewImageRowPixels.GetLength(1) && j < imagePixels.GetLength(1) - 1 - row.Value.startingIndex; j++)
                {
                    if (row.Key < imagePixels.GetLength(0))
                        imagePixels[row.Key, row.Value.startingIndex + j] = NewImageRowPixels[0, j];
                }

            }
        }

        internal void SetOjectOnImage(int colStart, int rowStart, int treshold)
        {
            if (imageObject.ImagePixels == null)
                return;

            int srcH = imageObject.ImagePixels.GetLength(0);
            int srcW = imageObject.ImagePixels.GetLength(1);

            int dstH = imagePixels.GetLength(0);
            int dstW = imagePixels.GetLength(1);

            for (int y = 0; y < srcH; y++)
            {
                int dstY = y + rowStart;
                if (dstY < 0 || dstY >= dstH)
                    continue;

                for (int x = 0; x < srcW; x++)
                {
                    int dstX = x + colStart;
                    if (dstX < 0 || dstX >= dstW)
                        continue;

                    Color src = imageObject.ImagePixels[y, x];
                    if (src.A == 0)
                        continue;

                    src = DeWhite(src);

                    Color dst = imagePixels[dstY, dstX];
                    imagePixels[dstY, dstX] = AlphaBlend(dst, src, 0.85f);
                }
            }
        }

        Color AlphaBlend(Color bg, Color fg, float weight)
        {
            weight = Clamp(weight, 0f, 1f);

            float a = fg.A / 255f;          // REAL alpha (unchanged)
            float w = weight;               // perceptual weight
            float inv = 1f - a;

            byte r = (byte)(fg.R * w * a + bg.R * inv);
            byte g = (byte)(fg.G * w * a + bg.G * inv);
            byte b = (byte)(fg.B * w * a + bg.B * inv);

            return Color.FromArgb(255, r, g, b); // stay opaque
        }

        private float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static Color DeWhite(Color c)
        {
            if (c.A == 255 || c.A == 0)
                return c;

            float a = c.A / 255f;

            byte r = ClampToByte((c.R - 255 * (1 - a)) / a);
            byte g = ClampToByte((c.G - 255 * (1 - a)) / a);
            byte b = ClampToByte((c.B - 255 * (1 - a)) / a);

            return Color.FromArgb(c.A, r, g, b);
        }

        private static byte ClampToByte(float v)
        {
            if (v < 0f) return 0;
            if (v > 255f) return 255;
            return (byte)v;
        }

        internal void SetOjectOnImageMagic(int colStart, int rowStart, int treshold)
        {
            tempPixels = new Color[imagePixels.GetLength(0), imagePixels.GetLength(1)];
            ImageAnalyzer.PaintImageInColor(tempPixels, Color.Black);

            if (imageObject.ImagePixels != null)
            {
                for (int i = 0; i < imageObject.ImagePixels.GetLength(0) && i + rowStart < imagePixels.GetLength(0); i++)
                {
                    bool isMagicPixel = true;
                    for (int j = 0; j < imageObject.ImagePixels.GetLength(1) && j + colStart < imagePixels.GetLength(1); j++)
                    {
                        double diff = ImageAnalyzer.ColorDifferencePercentage(imageObject.ImagePixels[i, j], Color.White);
                        if (diff > treshold)
                        {
                            //if (isMagicPixel)
                            //{
                            SetMagicPixels(colStart, rowStart, i, j);
                            //    isMagicPixel = false;
                            //}
                            //else
                            //{
                            //    imagePixels[i + rowStart, j + colStart] = imageObject.ImagePixels[i, j];
                            //}
                        }
                    }
                }
            }

            ImageAnalyzer.SaveImage($@"{persistingPath}\tempPixels.jpg", tempPixels);
        }

        private void SetMagicPixels(int colStart, int rowStart, int i, int j)
        {
            double diff = ImageAnalyzer.ColorDifferencePercentage(imageObject.ImagePixels[i, j + 1], Color.White);
            if (diff > 20)
            {
                var currentBrightnes = ImageAnalyzer.GetPixelBrightness(imagePixels[i + rowStart, j + colStart]);
                var nextBrightnes = ImageAnalyzer.GetPixelBrightness(imageObject.ImagePixels[i, j + 1]);

                if (Math.Abs(currentBrightnes - nextBrightnes) > 0.05)
                {
                    //var targetBrightnes = ImageAnalyzer.GetPixelBrightness(imageObject.ImagePixels[i, j + 3]);
                    //SetAdjustedColor(imageObject.ImagePixels[i, j - 5], colStart, rowStart, i, j, currentBrightnes, targetBrightnes, -5, 0);
                    //SetAdjustedColor(imageObject.ImagePixels[i, j - 4], colStart, rowStart, i, j, currentBrightnes, targetBrightnes, -4, 0.2);
                    //SetAdjustedColor(imageObject.ImagePixels[i, j - 3], colStart, rowStart, i, j, currentBrightnes, targetBrightnes, -3, 0.4);

                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -9, 0.1);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -8, 0.2);

                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -7, 0.3);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -6, 0.4);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -5, 0.5);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -4, 0.6);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -3, 0.7);

                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -2, 0.8);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, -1, 0.9);
                    SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, nextBrightnes, 0, 1);

                    //SetAdjustedColor(colStart, rowStart, i, j, currentBrightnes, targetBrightnes, 3, 1);
                }
                else
                {
                    imagePixels[i + rowStart, j + colStart] = imageObject.ImagePixels[i, j];
                }
            }
        }

        private void SetAdjustedColor(int colStart, int rowStart, int i, int j, double currentBrightness, double targetBrightness, int k, double blendFactor)
        {
            Color targetPixel = imageObject.ImagePixels[i, j + k];
            double adjustedTargetBrightness2 = (currentBrightness * (1 - blendFactor)) + (targetBrightness * blendFactor);

            Color adjustedColor = ImageAnalyzer.AdjustPixelBrightness(targetPixel, currentBrightness, adjustedTargetBrightness2);
            double diff = ImageAnalyzer.ColorDifferencePercentage(adjustedColor, Color.White);
            if (diff > 10)
            {
                imagePixels[i + rowStart, j + k + colStart] = adjustedColor;
                tempPixels[i + rowStart, j + k + colStart] = adjustedColor;
            }
        }

        private void SetAdjustedColor(Color targetPixel, int colStart, int rowStart, int i, int j, double currentBrightness, double targetBrightness, int k, double blendFactor)
        {
            double adjustedTargetBrightness2 = (currentBrightness * (1 - blendFactor)) + (targetBrightness * blendFactor);
            Color adjustedColor = ImageAnalyzer.AdjustPixelBrightness(targetPixel, currentBrightness, adjustedTargetBrightness2);

            imagePixels[i + rowStart, j + k + colStart] = adjustedColor;
            tempPixels[i + rowStart, j + k + colStart] = adjustedColor;
        }

        internal void DrawPointsOnImage(List<ColorPoint> points)
        {
            int imageH = imagePixels.GetLength(0);
            int imageW = imagePixels.GetLength(1);
            foreach (var point in points)
            {
                if (point.Point.Y < imageH && point.Point.X < imageW)
                {
                    FillColorAroundPoint(point.Point, point.Color, point.BrushingSize);
                }
            }
        }

        internal void FillColorAroundPoint(Point point, Color color, int FloatingSize)
        {
            int imgH = imagePixels.GetLength(0);
            int imgW = imagePixels.GetLength(1);

            for (int i = 0; i < FloatingSize; i++)
            {
                for (int j = 0; j < FloatingSize; j++)
                {
                    int newY = point.Y + i;
                    int newX = point.X + j;

                    if (newY >= 0 && newY < imgH && newX >= 0 && newX < imgW)
                    {
                        imagePixels[newY, newX] = color;
                    }
                }
            }
        }

        public Bitmap ResizeAndFitImageToPanelScreen(string path)
        {
            var originalImage = new Bitmap(path);
            return ResizeAndFitImageToPanelScreen(originalImage);
        }

        public Bitmap ResizeAndFitImageToPanelScreen(Bitmap originalImage)
        {
            int newWidth, newHeight, startX, startY;

            double ratioX = (double)ScreenTargetWidth / originalImage.Width;
            double ratioY = (double)ScreenTargetHeight / originalImage.Height;
            double ratio = Math.Min(ratioX, ratioY);

            // Check if the original image is smaller than the target dimensions
            if (originalImage.Width <= ScreenTargetWidth && originalImage.Height <= ScreenTargetHeight)
            {
                newWidth = originalImage.Width;
                newHeight = originalImage.Height;
                startX = 0;
                startY = 0;
            }
            else
            {
                newWidth = (int)(originalImage.Width * ratio);
                newHeight = (int)(originalImage.Height * ratio);
                startX = 0;
                startY = 0;
            }

            Bitmap resizedImage = new Bitmap(ScreenTargetWidth, ScreenTargetHeight);

            using (Graphics graphics = Graphics.FromImage(resizedImage))
            {
                graphics.Clear(Color.Black);
                graphics.DrawImage(originalImage, startX, startY, newWidth, newHeight);
            }

            originalImage.Dispose();
            return resizedImage;
        }

        internal void MakeSmoother()
        {
            int treshold = 20;

            int counter = 0;
            for (int i = 0; i < imagePixels.GetLength(0) && i < imagePixels.GetLength(0); i++)
            {
                for (int j = 1; j < imagePixels.GetLength(1) && j < imagePixels.GetLength(1); j++)
                {
                    double diff = ImageAnalyzer.ColorDifferencePercentage(imagePixels[i, j], imagePixels[i, j - 1]);
                    if (diff > treshold)
                    {
                        if (ImageAnalyzer.IsColorBrighter(imagePixels[i, j], imagePixels[i, j - 1]))
                        {
                            imagePixels[i, j - 1] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.7);
                            imagePixels[i, j - 2] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.5);
                            imagePixels[i, j - 3] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.3);
                            imagePixels[i, j - 4] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.1);
                        }
                        //else
                        //{
                        //    imagePixels[i, j - 1] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.7);
                        //    imagePixels[i, j - 2] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.5);
                        //    imagePixels[i, j - 3] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.3);
                        //    imagePixels[i, j - 4] = ImageAnalyzer.DeemColor(imagePixels[i, j], 0.1);
                        //}

                        Console.WriteLine($"imagePixels[{i},{j}]={treshold}");
                        counter++;
                    }
                }
            }

            int counter2 = 0;
            for (int i = 0; i < imagePixels.GetLength(0) && i < imagePixels.GetLength(0); i++)
            {
                for (int j = 1; j < imagePixels.GetLength(1) && j < imagePixels.GetLength(1); j++)
                {
                    double diff = ImageAnalyzer.ColorDifferencePercentage(imagePixels[i, j], imagePixels[i, j - 1]);

                    if (diff > treshold)
                    {
                        //Console.WriteLine($"imagePixels[{i},{j}]={treshold}");
                        //counter2++;
                    }
                }
            }

            MessageBox.Show($"Done, Total Changes = {counter}, Total Changes = {counter2}");

            ImageAnalyzer.SaveImage(@"C:\Users\Eddie\Desktop\Project - Copy\imagePixels.jpg", imagePixels);
        }

        internal void ChangeContrast(int contrast = 30)
        {
            for (int i = 0; i < tempPixels.GetLength(0) && i < tempPixels.GetLength(0); i++)
            {
                for (int j = 1; j < tempPixels.GetLength(1) && j < tempPixels.GetLength(1); j++)
                {
                    var originalColor = tempPixels[i, j - 1];

                    int r = Math.Min(255, Math.Max(0, originalColor.R + contrast));
                    int g = Math.Min(255, Math.Max(0, originalColor.G + contrast));
                    int b = Math.Min(255, Math.Max(0, originalColor.B + contrast));

                    var darkenedColor = Color.FromArgb(originalColor.A, r, g, b);
                    imagePixels[i, j - 1] = darkenedColor;
                }
            }
        }

        public Color[,] ResizeImagePixels(Color[,] source, double sizeMultiplier)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            if (sizeMultiplier <= 0)
                throw new ArgumentException("sizeMultiplier must be > 0");

            int srcHeight = source.GetLength(0);
            int srcWidth = source.GetLength(1);

            int dstHeight = Math.Max(1, (int)Math.Round(srcHeight * sizeMultiplier));
            int dstWidth = Math.Max(1, (int)Math.Round(srcWidth * sizeMultiplier));

            var result = new Color[dstHeight, dstWidth];

            for (int y = 0; y < dstHeight; y++)
            {
                int srcY = Math.Min(
                    (int)(y / sizeMultiplier),
                    srcHeight - 1);

                for (int x = 0; x < dstWidth; x++)
                {
                    int srcX = Math.Min(
                        (int)(x / sizeMultiplier),
                        srcWidth - 1);

                    result[y, x] = source[srcY, srcX];
                }
            }

            return result;
        }

        public Bitmap CreateBitmapFromPixels(Color[,] pixels)
        {
            if (pixels == null)
                throw new ArgumentNullException(nameof(pixels));

            int height = pixels.GetLength(0);
            int width = pixels.GetLength(1);

            var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            var rect = new Rectangle(0, 0, width, height);
            var data = bmp.LockBits(rect, ImageLockMode.WriteOnly, bmp.PixelFormat);

            unsafe
            {
                byte* ptr = (byte*)data.Scan0;

                for (int y = 0; y < height; y++)
                {
                    byte* row = ptr + (y * data.Stride);

                    for (int x = 0; x < width; x++)
                    {
                        Color c = pixels[y, x];

                        int i = x * 4;
                        row[i + 0] = c.B;
                        row[i + 1] = c.G;
                        row[i + 2] = c.R;
                        row[i + 3] = c.A;
                    }
                }
            }

            bmp.UnlockBits(data);
            return bmp;
        }

    }
}
