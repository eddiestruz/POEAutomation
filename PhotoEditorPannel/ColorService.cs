using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;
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
            if (imageObject.ImagePixels != null)
            {
                for (int i = 0; i < imageObject.ImagePixels.GetLength(0) && i + rowStart < imagePixels.GetLength(0); i++)
                {
                    for (int j = 0; j < imageObject.ImagePixels.GetLength(1) && j + colStart < imagePixels.GetLength(1); j++)
                    {
                        if (i < imagePixels.GetLength(0) + rowStart && j < imagePixels.GetLength(1) + colStart)
                        {
                            if (j + colStart >= 0)
                            {

                                double diff = ImageAnalyzer.ColorDifferencePercentage(imageObject.ImagePixels[i, j], Color.White);
                                if (diff > treshold)
                                    imagePixels[i + rowStart, j + colStart] = imageObject.ImagePixels[i, j];
                            }
                        }
                    }
                }
            }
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
    }
}
