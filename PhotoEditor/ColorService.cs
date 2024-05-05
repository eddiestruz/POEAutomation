using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace PhotoEditor
{
    public class ColorService
    {
        public bool FocusOnImageObject { get; set; }
        public Bitmap image { get; set; }
        public Color[,] imagePixels { get; set; }
        public Color[,] orgImagePixels { get; set; }

        public ImageModel imageObject { get; set; }

        public int ScreenTargetWidth { get; set; }
        public int ScreenTargetHeight { get; set; }

        //public Dictionary<int, SelectedRow> selectedRows { get; set; }
        //public List<Point> selectionPoints { get; set; }

        public string persistingPath = @"C:\Users\Eddie\Desktop\Project - Copy";

        public ColorService()
        {
            //selectionPoints = new List<Point>();

            imageObject = new ImageModel();

            ScreenTargetWidth = 1632;
            ScreenTargetHeight = 918;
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
                        double diff = ImageAnalyzer.ColorDifferencePercentage(imageObject.ImagePixels[i, j], Color.White);
                        if (diff > treshold)
                            imagePixels[i + rowStart, j + colStart] = imageObject.ImagePixels[i, j];
                    }
                }
            }
        }

        internal void DrawPointsOnImage(List<ColorPoint> points, int zoomMultiplier, Point scrollPoint)
        {
            int imageH = imagePixels.GetLength(0);
            int imageW = imagePixels.GetLength(1);
            foreach (var point in points)
            {
                point.Point = new Point((point.Point.X - scrollPoint.X + 1) / zoomMultiplier, (point.Point.Y - scrollPoint.Y + 1) / zoomMultiplier);

                if (point.Point.Y < imageH && point.Point.X < imageW)
                {
                    FillColorAroundPoint(point.Point, point.Color, point.BrushingSize / zoomMultiplier);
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
    }
}
