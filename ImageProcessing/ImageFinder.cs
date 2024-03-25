using ImageProcessing.Interfaces;
using System;
using System.Drawing;

namespace ImageProcessing
{
    public class ImageFinder : WaitForImageAndClick
    {
        public ImageFinder(Color[,] imgMatrix) : base(imgMatrix) { }
        public ImageFinder(Color[,] imgMatrix, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imgMatrix, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }
        public ImageFinder(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst) : base(imgMatrix, imgMatrixNeedsToAppearFirst) { }
        public ImageFinder(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imgMatrix, imgMatrixNeedsToAppearFirst, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }

        public ImageFinder(string imageName, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imageName, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }
    }
}
