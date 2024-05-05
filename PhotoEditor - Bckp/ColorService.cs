using ImageProcessing;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace PhotoEditor
{
    internal class ColorService
    {
        public bool FocusOnImageObject { get; set; }
        public Bitmap image { get; set; }
        public Color[,] imagePixels { get; set; }
        public Color[,] orgImagePixels { get; set; }

        public ImageModel imageObject { get; set; }

        //public Dictionary<int, SelectedRow> selectedRows { get; set; }
        //public List<Point> selectionPoints { get; set; }

        public string persistingPath = @"C:\Users\Eddie\Desktop\Project - Copy";

        public ColorService()
        {
            //selectionPoints = new List<Point>();

            imageObject = new ImageModel();
        }

        public void LoadImage(string path)
        {
            image = new Bitmap(path);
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

        internal void SetOjectOnImage(int colStart, int rowStart)
        {
            for (int i = 0; i < imageObject.ImagePixels.GetLength(0) && i + rowStart < imagePixels.GetLength(0); i++)
            {
                for (int j = 0; j < imageObject.ImagePixels.GetLength(1) && j + colStart < imagePixels.GetLength(1); j++)
                {
                    double diff = ImageAnalyzer.ColorDifferencePercentage(imageObject.ImagePixels[i, j], Color.White);
                    if (diff > 15)
                        imagePixels[i + rowStart, j + colStart] = imageObject.ImagePixels[i, j];
                }
            }
        }
    }
}
