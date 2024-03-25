using ImageProcessing.Interfaces;
using System.Drawing;

namespace ImageProcessing
{
    public class ImageFinderIgnoreBlack : WaitForImageAndClickIngoreBlack
    {
        public ImageFinderIgnoreBlack(Color[,] imgMatrix) : base(imgMatrix) { }
        public ImageFinderIgnoreBlack(Color[,] imgMatrix, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imgMatrix, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }
        public ImageFinderIgnoreBlack(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst) : base(imgMatrix, imgMatrixNeedsToAppearFirst) { }
        public ImageFinderIgnoreBlack(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imgMatrix, imgMatrixNeedsToAppearFirst, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }
        public ImageFinderIgnoreBlack(string imageName) : base(imageName) { }
        public ImageFinderIgnoreBlack(string imageName, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd) : base(imageName, WidthStart, WidthEnd, HieghtStart, HieghtEnd) { }
    }
}
