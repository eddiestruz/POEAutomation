using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing
{
    public class ImageAnalyzer
    {
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetDesktopWindow();
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr GetWindowDC(IntPtr window);
        [DllImport("gdi32.dll", SetLastError = true)]
        public static extern uint GetPixel(IntPtr dc, int x, int y);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern int ReleaseDC(IntPtr window, IntPtr dc);

        private static int HeightSampleRate = 20;
        private static int WidthSampleRate = 12;

        private static ScreenCapture sc = new ScreenCapture();

        public static System.Drawing.Image SnapScreen(string SnapName)
        {
            System.Drawing.Image img = SnapScreen();
            if (SnapName != null)
            {
                img.Save(SnapName, ImageFormat.Jpeg);
            }
            return img;
        }

        public static System.Drawing.Image SnapScreen()
        {
            return sc.CaptureScreen();
        }

        public static bool CheckIfPixelsAreSimilareRedText(Color Pixel1, Color Pixel2)
        {
            bool isPixel1Red = Pixel1.R >= 100 && Pixel1.R <= 150 && Pixel1.G <= 100 && Pixel1.B <= 50;
            bool isPixel2Red = Pixel2.R >= 100 && Pixel2.R <= 150 && Pixel2.G <= 100 && Pixel2.B <= 50;
            if (isPixel1Red == true && isPixel2Red == true)
                return true;
            if (isPixel1Red == false && isPixel2Red == false)
                return true;
            return false;
        }

        public static bool CheckIfPixelsAreSimilareIgnoreDark(Color Pixel1, Color Pixel2)
        {
            //if Both Pixels are Dark
            if (Pixel1.R <= 70 && Pixel1.G <= 70 && Pixel1.B <= 70)
                if (Pixel2.R <= 70 && Pixel2.G <= 70 && Pixel2.B <= 70)
                    return true;
            if (Math.Abs(Pixel1.R - Pixel2.R) <= 40 && Math.Abs(Pixel1.G - Pixel2.G) <= 40 && Math.Abs(Pixel1.B - Pixel2.B) <= 40)
                return true;
            return false;
        }
        public static bool CheckIfPixelsAreSimilare(Color Pixel1, Color Pixel2)
        {
            if (Math.Abs(Pixel1.R - Pixel2.R) <= 40 && Math.Abs(Pixel1.G - Pixel2.G) <= 40 && Math.Abs(Pixel1.B - Pixel2.B) <= 40)
                return true;
            return false;
        }
        public static bool CheckIfPixelsVerySimilare(Color Pixel1, Color Pixel2)
        {
            if (Math.Abs(Pixel1.R - Pixel2.R) <= 5 && Math.Abs(Pixel1.G - Pixel2.G) <= 5 && Math.Abs(Pixel1.B - Pixel2.B) <= 5)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsGolden(Color Pixel1)
        {
            if (Pixel1.G >= 130 && Pixel1.G <= 160 && Pixel1.R >= 160 && Pixel1.R <= 190 && Pixel1.B >= 5 && Pixel1.B <= 45)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsPurple(Color Pixel1)
        {
            if (Pixel1.R >= 60 && Pixel1.R <= 80 && Pixel1.G <= 80 && Pixel1.G >= 60 && Pixel1.B <= 105 && Pixel1.B >= 85)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsGray(Color Pixel1)
        {
            if (Pixel1.R <= 135 && Pixel1.R >= 95 && Pixel1.G <= 135 && Pixel1.G >= 95 && Pixel1.B <= 135 && Pixel1.B >= 95)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsBoxGray(Color Pixel1)
        {
            if (Pixel1.R <= 114 && Pixel1.R >= 100 && Pixel1.G <= 107 && Pixel1.G >= 95 && Pixel1.B <= 105 && Pixel1.B >= 92)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsGreen(Color Pixel1)
        {
            if (Pixel1.G >= 190 && Pixel1.G > Pixel1.B * 2 && Pixel1.G > Pixel1.R * 2)
                return true;
            return false;
        }
  
        public static bool CheckIfDarkAndWhitePixelsAreMatchingInLocation(Color[,] ThaScreenImage, Color[,] Chest, int HStart, int WStart)
        {
            for (int i = 0; i < Chest.GetLength(0); i += Chest.GetLength(0) / 4)
            {
                for (int j = 0; j < Chest.GetLength(1); j += 3)
                {
                    if (!(ImageAnalyzer.CheckIfPixelIsWhite(Chest[i, j]) == ImageAnalyzer.CheckIfPixelIsWhite(ThaScreenImage[HStart + i, WStart + j])))
                        return false;
                    if (!(ImageAnalyzer.CheckIfPixelIsDark(Chest[i, j]) == ImageAnalyzer.CheckIfPixelIsDark(ThaScreenImage[HStart + i, WStart + j])))
                        return false;
                }
            }
            return true;
        }
        public static int GetAmountOfWhitePixelsFromList(List<Color> PixelsList)
        {
            int counter = 0;
            foreach (var Pixel in PixelsList)
                if (CheckIfPixelIsWhite(Pixel) == true)
                    counter++;
            return counter;
        }
        public static bool CheckIfPixelIsWhite(Color Pixel1)
        {
            if (Pixel1.G >= 170 && Pixel1.B > 170 && Pixel1.R > 170)
                return true;
            return false;
        }
        public static bool CheckIfPixelIsDark(Color Pixel1)
        {
            if (Pixel1.G < 80 && Pixel1.B < 80 && Pixel1.R < 80)
                return true;
            return false;
        }
        public static bool CheckIfPartOfRowIsGolden(Color[,] BigImagePixels, int H, int W, int WantedRezef)
        {

            int Width = BigImagePixels.GetLength(1);
            if (Width < W + WantedRezef)
                return false;
            for (int j = W; j < W + WantedRezef; j++)
            {
                if (CheckIfPixelIsGolden(BigImagePixels[H, j]) == false)
                    return false;
            }
            return true;
        }
        public static bool CheckIfPartOfRowIsPurple(Color[,] BigImagePixels, int H, int W, int WantedRezef)
        {

            int Width = BigImagePixels.GetLength(1);
            if (Width < W + WantedRezef)
                return false;
            for (int j = W; j < W + WantedRezef; j++)
            {
                if (CheckIfPixelIsPurple(BigImagePixels[H, j]) == false)
                    return false;
            }
            return true;
        }
        public static bool CheckIfPartOfRowIsGray(Color[,] BigImagePixels, int H, int W, int WantedRezef)
        {

            int Width = BigImagePixels.GetLength(1);
            if (Width < W + WantedRezef)
                return false;
            for (int j = W; j < W + WantedRezef; j++)
            {
                if (CheckIfPixelIsBoxGray(BigImagePixels[H, j]) == false)
                    return false;
            }
            return true;
        }
        public static bool CheckIfPartOfRowIsGreen(Color[,] BigImagePixels, int H, int W, int WantedRezef)
        {
            int Width = BigImagePixels.GetLength(1);
            if (Width < W + WantedRezef)
                return false;
            for (int j = W; j < W + WantedRezef; j++)
            {
                if (CheckIfPixelIsGreen(BigImagePixels[H, j]) == false)
                    return false;
            }
            return true;
        }
        public static Point FindGoldRowInImage(object BigImagePixelsObj)
        {
            object[] DataObjects = (object[])BigImagePixelsObj;
            Color[,] BigImagePixels = (Color[,])DataObjects[0];

            int Hieght = BigImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1);

            for (int i = 0; i < Hieght; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    if (CheckIfPartOfRowIsGolden(BigImagePixels, i, j, 70))
                    {
                        return new Point(i, j);
                    }
                }
            }
            return new Point(-1, -1);
        }
        public static Point FindPurpleRowInImage(object BigImagePixelsObj)
        {
            object[] DataObjects = (object[])BigImagePixelsObj;
            Color[,] BigImagePixels = (Color[,])DataObjects[0];

            int Hieght = BigImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1);

            for (int i = 0; i < Hieght; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    if (CheckIfPartOfRowIsPurple(BigImagePixels, i, j, 130))
                    {
                        return new Point(i, j);
                    }
                }
            }
            return new Point(-1, -1);
        }
        public static Point FindGrayRowInImage(object BigImagePixelsObj)
        {
            object[] DataObjects = (object[])BigImagePixelsObj;
            Color[,] BigImagePixels = (Color[,])DataObjects[0];

            int Hieght = BigImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1);

            for (int i = 0; i < Hieght; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    if (CheckIfPartOfRowIsGray(BigImagePixels, i, j, 130))
                    {
                        return new Point(i, j);
                    }
                }
            }
            return new Point(-1, -1);
        }
        


        public static Point FindImageInImage(Color[,] BigImagePixels, Color[,] SmallerImagePixels)
        {
            return FindImageInImage(BigImagePixels, SmallerImagePixels, 0, BigImagePixels.GetLength(0), 0, BigImagePixels.GetLength(1));
        }

        public static Point FindImageInImage(Color[,] BigImagePixels, Color[,] SmallerImagePixels, int HStart, int HEnd, int WStart, int WEnd)
        {

            int Hieght = BigImagePixels.GetLength(0) - SmallerImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1) - SmallerImagePixels.GetLength(1);


            for (int i = HStart; i <= HEnd; i++)
            {
                for (int j = WStart; j <= WEnd; j++)
                {
                    if (FindImageInImageAtLocation(BigImagePixels, SmallerImagePixels, i, j) == true)
                    {
                        return new Point(i, j);
                    }
                }
            }
            return new Point(-1, -1);
        }


        private static bool FindImageInImageAtLocation(Color[,] ImagePixels, Color[,] SmallerImage, int HieghtStartLocation, int WidthStartLocation)
        {
            if (HieghtStartLocation + SmallerImage.GetLength(0) - 2 >= ImagePixels.GetLength(0))
                return false;
            if (WidthStartLocation + SmallerImage.GetLength(1) - 2 >= ImagePixels.GetLength(1))
                return false;
            for (int i = 0; i < SmallerImage.GetLength(0) - 1; i++)
            {
                for (int j = 0; j < SmallerImage.GetLength(1) - 1; j++)
                {
                    //if (CheckIfPixelIsDark(SmallerImage[i, j]) != true || CheckIfPixelIsDark(ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) != true)
                    if (CheckIfPixelsVerySimilare(SmallerImage[i, j], ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) == false)
                        return false;
                }
            }

            return true;
        }

        public static Point FindImageInImageMatchPercentRedText(Color[,] ImagePixels, Color[,] SmallerImage)
        {
            return FindImageInImageMatchPercentRedText(ImagePixels, SmallerImage, 0, ImagePixels.GetLength(1), 0, ImagePixels.GetLength(0));
        }
        public static Point FindImageInImageMatchPercentRedText(Color[,] ImagePixels, Color[,] SmallerImage, double Similarity)
        {
            return FindImageInImageMatchPercentRedText(ImagePixels, SmallerImage, Similarity, 0, ImagePixels.GetLength(0), 0, ImagePixels.GetLength(1));
        }
        public static Point FindImageInImageMatchPercentRedText(Color[,] ImagePixels, Color[,] SmallerImage, int HHFrom, int HHTo, int WWFrom, int WWTo)
        {
            return FindImageInImageMatchPercentRedText(ImagePixels, SmallerImage, 0.95, HHFrom, HHTo, WWFrom, WWTo);
        }
        public static Point FindImageInImageMatchPercentRedText(Color[,] BigImagePixels, Color[,] SmallerImagePixels, double WantedMatch, int HStart, int HEnd, int WStart, int WEnd)
        {
            int Hieght = BigImagePixels.GetLength(0) - SmallerImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1) - SmallerImagePixels.GetLength(1);
            Point Location = new Point(-1, -1);
            double MaxMatch = 0;
            for (int i = HStart; i <= HEnd; i++)
            {
                for (int j = WStart; j <= WEnd; j++)
                {
                    double Match = FindImageInImageAtLocationMatchPercentRedText(BigImagePixels, SmallerImagePixels, i, j);
                    if (Match > MaxMatch || Match == 1)
                    {
                        MaxMatch = Match;
                        Location = new Point(i, j);
                    }
                }
            }
            if (MaxMatch >= WantedMatch)
                return Location;
            return new Point(-1, -1);
        }




        public static Point FindImageInImageMatchPercentIgnoreDark(Color[,] ImagePixels, Color[,] SmallerImage)
        {
            return FindImageInImageMatchPercentIgnoreDark(ImagePixels, SmallerImage, 0, ImagePixels.GetLength(1), 0, ImagePixels.GetLength(0));
        }
        public static Point FindImageInImageMatchPercentIgnoreDark(Color[,] ImagePixels, Color[,] SmallerImage, double Similarity)
        {
            return FindImageInImageMatchPercentIgnoreDark(ImagePixels, SmallerImage, Similarity, 0, ImagePixels.GetLength(0), 0, ImagePixels.GetLength(1));
        }
        public static Point FindImageInImageMatchPercentIgnoreDark(Color[,] ImagePixels, Color[,] SmallerImage, int HHFrom, int HHTo, int WWFrom, int WWTo)
        {
            return FindImageInImageMatchPercentIgnoreDark(ImagePixels, SmallerImage, 0.95, HHFrom, HHTo, WWFrom, WWTo);
        }
        public static Point FindImageInImageMatchPercentIgnoreDark(Color[,] BigImagePixels, Color[,] SmallerImagePixels, double WantedMatch, int HStart, int HEnd, int WStart, int WEnd)
        {
            int Hieght = BigImagePixels.GetLength(0) - SmallerImagePixels.GetLength(0);
            int Width = BigImagePixels.GetLength(1) - SmallerImagePixels.GetLength(1);
            Point Location = new Point(-1, -1);
            double MaxMatch = 0;
            for (int i = HStart; i <= HEnd; i++)
            {
                for (int j = WStart; j <= WEnd; j++)
                {
                    double Match = FindImageInImageAtLocationMatchPercentIgnoreDark(BigImagePixels, SmallerImagePixels, i, j);
                    if (Match > MaxMatch || Match == 1)
                    {
                        MaxMatch = Match;
                        Location = new Point(i, j);
                    }
                }
            }
            if (MaxMatch >= WantedMatch)
                return Location;
            return new Point(-1, -1);
        }
        public static double FindImageInImageAtLocationMatchPercentRedText(Color[,] ImagePixels, Color[,] SmallerImage, int HieghtStartLocation, int WidthStartLocation)
        {
            double Matches = 0;
            double Counter = 0;
            if (HieghtStartLocation + SmallerImage.GetLength(0) - 2 >= ImagePixels.GetLength(0))
                return 0;
            if (WidthStartLocation + SmallerImage.GetLength(1) - 2 >= ImagePixels.GetLength(1))
                return 0;
            for (int i = 0; i < SmallerImage.GetLength(0) - 1; i += 3)
            {
                for (int j = 0; j < SmallerImage.GetLength(1) - 1; j += 5)
                {
                    Counter++;
                    if (CheckIfPixelsAreSimilareRedText(SmallerImage[i, j], ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) == true)
                        Matches++;
                    if (Counter > 10)
                        if (Matches / Counter < 0.3)
                            return 0;
                }
            }
            if (Counter == 0)
                return 0;
            return Matches / Counter;

        }

        public static double FindImageInImageAtLocationMatchPercentIgnoreDark(Color[,] ImagePixels, Color[,] SmallerImage, int HieghtStartLocation, int WidthStartLocation)
        {
            double Matches = 0;
            double Counter = 0;
            if (HieghtStartLocation + SmallerImage.GetLength(0) - 2 >= ImagePixels.GetLength(0))
                return 0;
            if (WidthStartLocation + SmallerImage.GetLength(1) - 2 >= ImagePixels.GetLength(1))
                return 0;

            for (int i = 0; i < SmallerImage.GetLength(0) - 1; i += 3)
            {
                for (int j = 0; j < SmallerImage.GetLength(1) - 1; j += 5)
                {
                    Counter++;
                    if (CheckIfPixelsAreSimilareIgnoreDark(SmallerImage[i, j], ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) == true)
                        Matches++;
                    if (Counter > 10)
                        if (Matches / Counter < 0.3)
                            return 0;
                }
            }
            if (Counter == 0)
                return 0;
            return Matches / Counter;
        }
        public static Point FindImageInImageMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage)
        {
            return FindImageInImageMatchPercent(ImagePixels, SmallerImage, 0, ImagePixels.GetLength(1), 0, ImagePixels.GetLength(0));
        }
        public static Point FindImageInImageMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage, double Similarity)
        {
            return FindImageInImageMatchPercent(ImagePixels, SmallerImage, Similarity, 0, ImagePixels.GetLength(1), 0, ImagePixels.GetLength(0));
        }
        public static Point FindImageInImageMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage, int WidthFrom, int WidthTo, int HightFrom, int HightTo)
        {
            return FindImageInImageMatchPercent(ImagePixels, SmallerImage, 0.95, WidthFrom, WidthTo, HightFrom, HightTo);
        }
        public static Point FindImageInImageMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage, double SimiliarityPercent, int WidthFrom, int WidthTo, int HightFrom, int HightTo)
        {
            double MaxMatches = 0;
            Point Location = new Point(-1, -1);
            for (int i = HightFrom; i < HightTo - 1; i++)
            {
                for (int j = WidthFrom; j < WidthTo - 1; j++)
                {
                    double MatchPercent = FindImageInImageAtLocationMatchPercent(ImagePixels, SmallerImage, i, j);
                    if (MatchPercent > MaxMatches)
                    {
                        MaxMatches = MatchPercent;
                        if (MatchPercent > SimiliarityPercent)
                        {
                            Location = new Point(i, j);
                        }
                    }
                }
            }
            return Location;
        }
        public static bool FindLoadingScreenMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage)
        {
            //row 792 c 747
            int Matches = 0;
            int k = 0;
            Point Location = new Point(-1, -1);

            if (CheckIfPixelsVerySimilare(SmallerImage[0, 0], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (CheckIfPixelsVerySimilare(SmallerImage[0, k], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (CheckIfPixelsVerySimilare(SmallerImage[0, k], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (CheckIfPixelsVerySimilare(SmallerImage[0, k], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (CheckIfPixelsVerySimilare(SmallerImage[0, k], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (CheckIfPixelsVerySimilare(SmallerImage[0, k], ImagePixels[792, 747 + k]) == true)
                Matches++;
            k += 10;
            if (Matches >= 5)
                return true;
            return false;
        }

        public static bool FindStashLoadingScreenMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage)
        {
            int Matches = 0;
            Point Location = new Point(-1, -1);

            if (CheckIfPixelsVerySimilare(SmallerImage[200, 200], ImagePixels[200, 200]) == true)
                Matches++;
            if (CheckIfPixelsVerySimilare(SmallerImage[250, 250], ImagePixels[250, 250]) == true)
                Matches++;
            if (CheckIfPixelsVerySimilare(SmallerImage[300, 300], ImagePixels[300, 300]) == true)
                Matches++;
            if (CheckIfPixelsVerySimilare(SmallerImage[350, 350], ImagePixels[350, 350]) == true)
                Matches++;
            if (CheckIfPixelsVerySimilare(SmallerImage[400, 400], ImagePixels[400, 400]) == true)
                Matches++;
            if (CheckIfPixelsVerySimilare(SmallerImage[450, 450], ImagePixels[450, 450]) == true)
                Matches++;
            if (Matches >= 5)
                return true;
            return false;
        }

        public static double FindStashLoadingScreenAtLocationMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage, int HieghtStartLocation, int WidthStartLocation)
        {
            double Matches = 0;
            double Counter = 0;
            if (HieghtStartLocation + SmallerImage.GetLength(0) - 2 >= ImagePixels.GetLength(0))
                return 0;
            if (WidthStartLocation + SmallerImage.GetLength(1) - 2 >= ImagePixels.GetLength(1))
                return 0;

            for (int i = 0; i < SmallerImage.GetLength(0) - 1; i += 50)
            {
                for (int j = 0; j < SmallerImage.GetLength(1) - 1; j += 100)
                {
                    Counter++;
                    if (CheckIfPixelsAreSimilare(SmallerImage[i, j], ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) == true)
                        Matches++;
                    if (Counter > 10)
                        if (Matches / Counter < 0.3)
                            return 0;


                }
            }
            if (Counter == 0)
                return 0;
            return Matches / Counter;
        }
        public static double FindImageInImageAtLocationMatchPercent(Color[,] ImagePixels, Color[,] SmallerImage, int HieghtStartLocation, int WidthStartLocation)
        {
            double Matches = 0;
            double Counter = 0;
            if (HieghtStartLocation + SmallerImage.GetLength(0) - 2 >= ImagePixels.GetLength(0))
                return 0;
            if (WidthStartLocation + SmallerImage.GetLength(1) - 2 >= ImagePixels.GetLength(1))
                return 0;

            for (int i = 0; i < SmallerImage.GetLength(0) - 1; i += 5)
            {
                for (int j = 0; j < SmallerImage.GetLength(1) - 1; j += 10)
                {
                    Counter++;
                    if (CheckIfPixelsAreSimilare(SmallerImage[i, j], ImagePixels[HieghtStartLocation + i, WidthStartLocation + j]) == true)
                        Matches++;
                    if (Counter > 10)
                        if (Matches / Counter < 0.3)
                            return 0;


                }
            }
            if (Counter == 0)
                return 0;
            return Matches / Counter;
        }

        public static Point FindImageInSampledImage(Color[,] ImagePixels, Color[,] SampledImage)
        {

            int Hieght = ImagePixels.GetLength(0) - SampledImage.GetLength(0);
            int Width = ImagePixels.GetLength(1) - SampledImage.GetLength(1);



            var List = new[] { new { Point = new Point(-1, -1) } }.ToList();

            for (int i = 0; i < Hieght; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    if (FindImageInSampledImageAtLocation(ImagePixels, SampledImage, i, j) == true)
                    {
                        List.Add(new { Point = new Point(i, j) });
                        //return new Point(i, j);
                    }
                }
            }
            return new Point(-1, -1);
        }
        private static bool FindImageInSampledImageAtLocation(Color[,] ImagePixels, Color[,] SampledImage, int HieghtStartLocation, int WidthStartLocation)
        {

            if (WidthStartLocation + (SampledImage.GetLength(1) - 2) * WidthSampleRate >= ImagePixels.GetLength(1))
                return false;
            if (HieghtStartLocation + (SampledImage.GetLength(0) - 2) * HeightSampleRate >= ImagePixels.GetLength(0))
                return false;

            for (int i = 0; i < SampledImage.GetLength(0) - 1 && HieghtStartLocation + i * HeightSampleRate < ImagePixels.GetLength(0); i++)
            {
                for (int j = 0; j < SampledImage.GetLength(1) - 1; j++)
                {
                    //if (SampledImage[i, j] != ImagePixels[HieghtStartLocation + i * HeightSampleRate, WidthStartLocation + j * WidthSampleRate])
                    if (CheckIfPixelsAreSimilare(SampledImage[i, j], ImagePixels[HieghtStartLocation + i * HeightSampleRate, WidthStartLocation + j * WidthSampleRate]))
                        return false;
                }
            }
            return true;
        }
        public static Point FindSimilareImageInSampledImage(Color[,] ImagePixels, Color[,] SampledImage)
        {

            int Hieght = ImagePixels.GetLength(0) - SampledImage.GetLength(0);
            int Width = ImagePixels.GetLength(1) - SampledImage.GetLength(1);

            Point MatchLocation = new Point(-1, -1);
            int Matches = 0;
            int MaxMatches = 0;
            int counter = 0;
            for (int i = 0; i < Hieght; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    counter++;
                    Matches = FindSimilareImageInSampledImageAtLocation(ImagePixels, SampledImage, i, j);
                    if (Matches > MaxMatches)
                    {
                        MaxMatches = Matches;
                        MatchLocation = new Point(i, j);
                    }
                }
            }
            if (MaxMatches > 50)
                return MatchLocation;
            else
                return new Point(-1, -1);
        }
        private static int FindSimilareImageInSampledImageAtLocation(Color[,] ImagePixels, Color[,] SampledImage, int HieghtStartLocation, int WidthStartLocation)
        {
            int matches = 0;
            int counter = 0;
            for (int i = 0; i < SampledImage.GetLength(0) - 1 && HieghtStartLocation + i * HeightSampleRate < ImagePixels.GetLength(0); i++)
            {
                for (int j = 0; j < SampledImage.GetLength(1) - 1 && WidthStartLocation + j * WidthSampleRate < ImagePixels.GetLength(1); j++)
                {
                    counter++;
                    if (CheckIfPixelsAreSimilare(SampledImage[i, j], ImagePixels[HieghtStartLocation + i * HeightSampleRate, WidthStartLocation + j * WidthSampleRate]) == true)
                        matches++;
                }
            }

            return matches;
        }

        public static Color[,] GetImage(string ImageName)
        {
            System.Drawing.Image NewImage = (Bitmap)Bitmap.FromFile(ImageName);
            Bitmap Image = ConvertToFormat((Bitmap)Bitmap.FromFile(ImageName), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            NewImage.Dispose();
            Color[,] NewColoredImage = ImageAnalyzer.GetPixels(Image);
            Image.Dispose();
            return NewColoredImage;
        }

        public static Color[,] GetImage(System.Drawing.Image Image)
        {
            Bitmap BtmImage = ConvertToFormat(Image, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Image.Dispose();
            Color[,] NewColoredImage = ImageAnalyzer.GetPixels(BtmImage);
            BtmImage.Dispose();
            return NewColoredImage;
        }

        public static Color[,] GetImage(System.Drawing.Image Image, int WidthS, int WidthE, int HieghtS, int HieghtE)
        {
            Bitmap BtmImage = ConvertToFormat(Image, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            Image.Dispose();
            Color[,] NewColoredImage = ImageAnalyzer.GetPixels(BtmImage, WidthS, WidthE, HieghtS, HieghtE);
            BtmImage.Dispose();
            return NewColoredImage;
        }

        public static Color[,] GetPartOfImage(Color[,] Image, int WStart, int WEnd, int HStart, int HEnd)
        {
            Color[,] NewImage = new Color[HEnd - HStart, WEnd - WStart];
            int ii = 0;
            for (int i = HStart; i < HEnd; i++)
            {
                int jj = 0;
                for (int j = WStart; j < WEnd; j++)
                {
                    NewImage[ii, jj] = Image[i, j];
                    jj++;
                }
                ii++;
            }
            return NewImage;
        }

        private static Bitmap ConvertToFormat(System.Drawing.Image image, PixelFormat format)
        {
            Bitmap copy = new Bitmap(image.Width, image.Height, format);
            int count = 0;
            bool IsOk = false;
            while (IsOk != true)
            {
                try
                {
                    using (Graphics gr = Graphics.FromImage(copy))
                    {
                        gr.DrawImage(image, new Rectangle(0, 0, image.Width, image.Height));
                    }
                    image.Dispose();
                    IsOk = true;
                }
                catch (Exception)
                {
                    count++;
                    Thread.Sleep(100);
                    if (count > 10)
                    {
                        Console.WriteLine("failed to convert ConvertToFormat");
                    }
                }
            }
            return copy;
        }

        public static Color[,] GetPixels(Bitmap sourceImage)
        {

            Color[,] PTRMemoArr = new Color[(int)(sourceImage.Height), (int)(sourceImage.Width)];
            BitmapData bmData = sourceImage.LockBits(new Rectangle(0, 0, sourceImage.Width, sourceImage.Height), ImageLockMode.ReadWrite, sourceImage.PixelFormat);

            unsafe
            {
                for (int y = 0; y < bmData.Height; y++)
                {
                    byte* row = (byte*)bmData.Scan0 + (y * bmData.Stride);
                    for (int x = 0; x < bmData.Width; x++)
                    {
                        PTRMemoArr[y, x] = GetSinglePixelColor(bmData, y, x, row);
                    }
                }
            }

            sourceImage.UnlockBits(bmData);
            return PTRMemoArr;
        }
        public static Color[,] GetPixels(Bitmap sourceImage, int WidthS, int WidthE, int HieghtS, int HieghtE)
        {

            Color[,] PTRMemoArr = new Color[(int)(sourceImage.Height), (int)(sourceImage.Width)];
            BitmapData bmData = sourceImage.LockBits(new Rectangle(0, 0, sourceImage.Width, sourceImage.Height), ImageLockMode.ReadWrite, sourceImage.PixelFormat);

            unsafe
            {
                for (int y = 0; y < bmData.Height; y++)
                {
                    if (y>= HieghtS && y<= HieghtE)
                    {
                        byte* row = (byte*)bmData.Scan0 + (y * bmData.Stride);
                        for (int x = 0; x < bmData.Width; x++)
                        {
                            if (x >= WidthS && x <= WidthE)
                            {
                                PTRMemoArr[y, x] = GetSinglePixelColor(bmData, y, x, row);
                            }
                        }
                    }
                }
            }

            sourceImage.UnlockBits(bmData);
            return PTRMemoArr;
        }
        private static unsafe Color GetSinglePixelColor(BitmapData bmData, int y, int x, byte* row)
        {
            unsafe
            {
                //byte* row = (byte*)bmData.Scan0 + (y * bmData.Stride);

                byte B = row[(x * 4)];
                byte G = row[(x * 4) + 1];
                byte R = row[(x * 4) + 2];
                byte A = row[(x * 4) + 3];

                return Color.FromArgb(255, R, G, B);
            }
        }

        public static void SaveImage(string ImageName, Color[,] NewScreenImage4)
        {
            SaveImage(ImageName, NewScreenImage4, 0, NewScreenImage4.GetLength(0), 0, NewScreenImage4.GetLength(1));
        }

        public static void SaveImage(string ImageName, Color[,] NewScreenImage4, int HStart, int HEnd, int WStart, int WEnd)
        {
            Bitmap pic = new Bitmap(WEnd - WStart, HEnd - HStart, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            for (int x = 0; x < pic.Height; x++)
            {
                for (int y = 0; y < pic.Width; y++)
                {
                    Color c = NewScreenImage4[x + HStart, y + WStart];
                    pic.SetPixel(y, x, c);
                }
            }

            pic.Save(ImageName);
        }

        public static bool CheckIfPointSuccessfull(Point PointToVerify)
        {
            if (PointToVerify.X == -1 || PointToVerify.Y == -1)
                return false;
            return true;
        }

        //public static int CountWhiteStonePixelsInShadow(Color[,] Screen)
        //{
        //    int count = 0;
        //    for (int i = 100; i < 200; i++)
        //    {
        //        for (int j = 0; j < 350; j++)
        //        {
        //            if (Screen[i, j].R >= 35 && Screen[i, j].R <= 45 && Screen[i, j].G >= 40 && Screen[i, j].G <= 50 && Screen[i, j].B >= 55 && Screen[i, j].B <= 65)
        //            {
        //                if (Screen[i, j].B > Screen[i, j].G + 10 && Screen[i, j].G > Screen[i, j].R + 5)
        //                {
        //                    count++;
        //                }
        //            }
        //        }
        //    }
        //    return count;
        //}


        //public static int CountTreesShadowsPixels(Color[,] Screen)
        //{
        //    int count = 0;
        //    int Row = 480;
        //    for (int j = 0; j < 400; j++)
        //        if (Screen[Row, j].R >= 5 && Screen[Row, j].R <= 9 && Screen[Row, j].G >= 6 && Screen[Row, j].G <= 13 && Screen[Row, j].B >= 9 && Screen[Row, j].B <= 21)
        //            if (Screen[Row, j].B >= Screen[Row, j].G + 3 && Screen[Row, j].G >= Screen[Row, j].R + 1)
        //                count++;
        //    return count;
        //}

        //public static Point FindGreenRowInImage(object BigImagePixelsObj)
        //{
        //    object[] DataObjects = (object[])BigImagePixelsObj;
        //    Color[,] BigImagePixels = (Color[,])DataObjects[0];

        //    int Hieght = BigImagePixels.GetLength(0);
        //    int Width = BigImagePixels.GetLength(1);

        //    for (int i = 0; i < Hieght; i++)
        //    {
        //        for (int j = 0; j < Width; j++)
        //        {
        //            if (CheckIfPartOfRowIsGreen(BigImagePixels, i, j, 70))
        //            {
        //                return new Point(i, j);
        //            }
        //        }
        //    }
        //    return new Point(-1, -1);
        //}

        //public static Point CheckIfImageIsWInRange(Color[,] NewScreenImage, int HStart, int HEnd, int WStart, int WEnd)
        //{
        //    //ImageAnalyzer.SaveImage("ThisIsMyImage.jpg", NewScreenImage, HStart, HEnd, WStart, WEnd);

        //    for (int i = HStart; i < HEnd; i++)
        //    {
        //        for (int j = WStart; j < WEnd; j++)
        //        {
        //            if (CheckIfImageIsW(NewScreenImage, i, j) == true)
        //            {
        //                return new Point(i, j);
        //            }
        //        }
        //    }
        //    return new Point(-1, -1);

        //}

        //public static bool CheckIfImageIsW(Color[,] NewScreenImage3, int HStart, int WStart)
        //{
        //    List<Color> WhitePixelsList = new List<Color>();

        //    int MaxWhiteCounted = 0;
        //    int MaxDarkCounted = 0;
        //    try
        //    {

        //        WhitePixelsList.Add(NewScreenImage3[HStart, WStart]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 7, WStart + 3]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 2, WStart + 7]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 5, WStart + 2]);

        //        WhitePixelsList.Add(NewScreenImage3[HStart + 4, WStart + 2]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 10, WStart + 10]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 5, WStart + 7]);
        //        WhitePixelsList.Add(NewScreenImage3[HStart + 1, WStart + 14]);

        //        MaxWhiteCounted = ImageAnalyzer.GetAmountOfWhitePixelsFromList(WhitePixelsList);

        //    }
        //    catch (Exception)
        //    {
        //    }
        //    List<Color> DarkPixelsList = new List<Color>();
        //    try
        //    {

        //        DarkPixelsList.Add(NewScreenImage3[HStart + 4, WStart + 4]);
        //        DarkPixelsList.Add(NewScreenImage3[HStart + 3, WStart + 10]);

        //        DarkPixelsList.Add(NewScreenImage3[HStart + 8, WStart + 14]);
        //        DarkPixelsList.Add(NewScreenImage3[HStart + 8, WStart]);

        //        DarkPixelsList.Add(NewScreenImage3[HStart + 11, WStart + 7]);

        //        MaxDarkCounted = ImageAnalyzer.GetAmountOfDarkPixelsFromList(DarkPixelsList);

        //    }
        //    catch (Exception)
        //    {
        //    }
        //    if (MaxWhiteCounted >= 8 && MaxDarkCounted >= 5)
        //        return true;
        //    return false;
        //}

        //public static bool CheckIfPixelIsRed(Color Pixel1)
        //{
        //    if (Pixel1.R >= 100 && Pixel1.R > Pixel1.B * 2 && Pixel1.R > Pixel1.G * 2)
        //        return true;
        //    return false;
        //}
        //public static bool CheckIfPixelsListIsWhite(List<Color> PixelsList)
        //{
        //    foreach (var Pixel in PixelsList)
        //        if (CheckIfPixelIsWhite(Pixel) != true)
        //            return false;
        //    return true;
        //}
        //public static bool CheckIfPixelIsSand(Color Pixel1)
        //{
        //    if (Pixel1.R > 152 && Pixel1.R < 255 && Pixel1.G > 128 && Pixel1.G < 213 && Pixel1.B > 77 && Pixel1.B < 134)
        //    {
        //        double RDivG = (double)Pixel1.R / Pixel1.G;
        //        double GDivB = (double)Pixel1.G / Pixel1.B;
        //        if (GDivB <= 1.75 && GDivB >= 1.3 && RDivG <= 1.28 && RDivG >= 1.14)
        //            return true;
        //    }
        //    return false;
        //}
        //public static bool CheckIfPixelIsWetSand(Color Pixel1)
        //{
        //    if (Pixel1.R > 93 && Pixel1.R < 156 && Pixel1.G > 83 && Pixel1.G < 127 && Pixel1.B > 56 && Pixel1.B < 79)
        //    {
        //        double RDivG = (double)Pixel1.R / Pixel1.G;
        //        double GDivB = (double)Pixel1.G / Pixel1.B;
        //        if (GDivB <= 1.3 && GDivB >= 1.05 && RDivG <= 1.7 && RDivG >= 1.3)
        //            return true;
        //    }
        //    return false;
        //}
        //public static bool CheckIfPixelIsSea(Color Pixel1)
        //{
        //    if (Pixel1.R > 30 && Pixel1.R < 45 && Pixel1.G > 55 && Pixel1.G < 70 && Pixel1.B > 47 && Pixel1.B < 58)
        //    {
        //        //double RDivG = (double)Pixel1.R / Pixel1.G;
        //        //double GDivB = (double)Pixel1.G / Pixel1.B;
        //        //if (GDivB <= 1.3 && GDivB >= 1.05 && RDivG <= 1.7 && RDivG >= 1.3)
        //        return true;
        //    }
        //    return false;
        //}
        //public static Point CheckIfDarkAndWhitePixelsAreMatchingInScreen(object Data)
        //{
        //    object[] DataObjects = (object[])Data;
        //    Color[,] ThaScreenImage = (Color[,])DataObjects[0];
        //    Color[,] Chest = (Color[,])DataObjects[1];

        //    for (int i = 0; i < ThaScreenImage.GetLength(0) - Chest.GetLength(0) - 1; i++)
        //    {
        //        for (int j = 0; j < ThaScreenImage.GetLength(1) - Chest.GetLength(1) - 1; j++)
        //        {
        //            if (ImageAnalyzer.CheckIfDarkAndWhitePixelsAreMatchingInLocation(ThaScreenImage, Chest, i, j) == true)
        //                return new Point(i, j);
        //        }
        //    }
        //    return new Point(-1, -1);
        //}
        //public static int GetAmountOfDarkPixelsFromList(List<Color> PixelsList)
        //{
        //    int counter = 0;
        //    foreach (var Pixel in PixelsList)
        //        if (CheckIfPixelIsDark(Pixel) == true)
        //            counter++;
        //    return counter;
        //}
        //public static bool CheckIfPixelsListIsDark(List<Color> PixelsList)
        //{
        //    foreach (var Pixel in PixelsList)
        //        if (CheckIfPixelIsDark(Pixel) != true)
        //            return false;
        //    return true;
        //}


        //public static int GetNumberChangesInViewBorders(Color[,] NewImagePixels, Color[,] OldImagePixels)
        //{
        //    int Hieght = NewImagePixels.GetLength(0);
        //    int Width = NewImagePixels.GetLength(1);

        //    int ChangesInViewBorders = 0;
        //    for (int i = 50; i < Hieght; i++)
        //        if (CheckIfPixelsAreSimilare(NewImagePixels[i, 1], OldImagePixels[i, 1]) == false)
        //            ChangesInViewBorders++;

        //    for (int j = 1; j < Width; j++)
        //        if (CheckIfPixelsAreSimilare(NewImagePixels[50, j], OldImagePixels[50, j]) == false)
        //            ChangesInViewBorders++;
        //    return ChangesInViewBorders;
        //}
    }
}

