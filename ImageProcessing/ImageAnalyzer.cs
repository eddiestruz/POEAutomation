using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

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

        public static double GetPixelBrightness(Color Pixel1)
        {
            return (double)(Pixel1.G + Pixel1.B + Pixel1.R) / (3 * 255);
        }

        public static Color AdjustPixelBrightness(Color sourceColor, double currentBrightness, double targetBrightness)
        {
            if (currentBrightness == 0)
                currentBrightness = 0.0001;
            double brightnessRatio = targetBrightness / currentBrightness;

            byte r = Clamp((int)(sourceColor.R * brightnessRatio), 0, 255);
            byte g = Clamp((int)(sourceColor.G * brightnessRatio), 0, 255);
            byte b = Clamp((int)(sourceColor.B * brightnessRatio), 0, 255);
            return Color.FromArgb(sourceColor.A, r, g, b);
        }

        public static byte Clamp(int value, int min, int max)
        {
            if (value < min) return (byte)min;
            if (value > max) return (byte)max;
            return (byte)value;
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

        public static void PaintImageInColor(Color[,] Image, Color color)
        {
            for (int i = 0; i < Image.GetLength(0); i++)
            {
                for (int j = 0; j < Image.GetLength(1); j++)
                {
                    Image[i, j] = color;
                }
            }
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

        public static Color[,] GetImage(Image Image)
        {
            Bitmap BtmImage = ConvertToFormat(Image, PixelFormat.Format32bppArgb);
            Image.Dispose();
            Color[,] NewColoredImage = GetPixels(BtmImage);
            BtmImage.Dispose();
            return NewColoredImage;
        }

        public static Color[,] GetImage(System.Drawing.Image Image, int WidthS, int WidthE, int HieghtS, int HieghtE)
        {
            Bitmap BtmImage = ConvertToFormat(Image, PixelFormat.Format32bppArgb);
            Image.Dispose();
            Color[,] NewColoredImage = GetPixels(BtmImage, WidthS, WidthE, HieghtS, HieghtE);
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

        private static Bitmap ConvertToFormat(Image image, PixelFormat format)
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
                    if (y >= HieghtS && y <= HieghtE)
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

                byte a = 255;
                if (R > 250 && G > 250 && B > 250) 
                    a = 0;

                return Color.FromArgb(A, R, G, B);
            }
        }

        public static void SaveImage(string ImageName, Color[,] NewScreenImage4)
        {
            SaveImage(ImageName, NewScreenImage4, 0, NewScreenImage4.GetLength(0), 0, NewScreenImage4.GetLength(1));
        }

        public static void SaveImage(string ImageName, Color[,] NewScreenImage4, int HStart, int HEnd, int WStart, int WEnd)
        {
            Bitmap pic = new Bitmap(WEnd - WStart, HEnd - HStart, PixelFormat.Format32bppArgb);

            for (int x = 0; x < pic.Height; x++)
            {
                for (int y = 0; y < pic.Width; y++)
                {
                    Color c = NewScreenImage4[x + HStart, y + WStart];
                    pic.SetPixel(y, x, c);
                }
            }

            pic.Save(ImageName);
            pic.Dispose();
        }

        public static bool CheckIfPointSuccessfull(Point PointToVerify)
        {
            if (PointToVerify.X == -1 || PointToVerify.Y == -1)
                return false;
            return true;
        }

        public static Color CalculateAverageColor(Color[,] colors, int wStart, int wEnd)
        {
            int width = colors.GetLength(1);
            int height = colors.GetLength(0);

            long sumR = 0, sumG = 0, sumB = 0;
            int totalColors = height * (wEnd - wStart + 1);

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < wEnd - wStart + 1; j++)
                {
                    sumR += colors[i, j].R;
                    sumG += colors[i, j].G;
                    sumB += colors[i, j].B;
                }
            }

            int avgR = (int)(sumR / totalColors);
            int avgG = (int)(sumG / totalColors);
            int avgB = (int)(sumB / totalColors);

            return Color.FromArgb(255, avgR, avgG, avgB);
        }

        public static double ColorDifferencePercentage(Color color1, Color color2)
        {
            int redDifference = Math.Abs(color1.R - color2.R);
            int greenDifference = Math.Abs(color1.G - color2.G);
            int blueDifference = Math.Abs(color1.B - color2.B);

            double maxDifference = 255 * 3; // Maximum possible difference in RGB
            double actualDifference = redDifference + greenDifference + blueDifference;

            return (actualDifference / maxDifference) * 100;
        }

        public static bool IsColorBrighter(Color color1, Color color2)
        {
            int brightnessDiff = color1.R + color1.G + color1.B - color2.R - color2.G - color2.B;

            return brightnessDiff > 0;
        }

        public static Color DeemColor(Color color, double percent)
        {
            return Color.FromArgb(255, (int)(color.R * percent), (int)(color.G), (int)(color.B));
        }

        public static Color[,] ClearDiffPixelsFromAvgColor(Color[,] image, Color averageColor, double thresholdPercentage)
        {
            for (int i = 0; i < image.GetLength(0); i++)
            {
                for (int j = 0; j < image.GetLength(1); j++)
                {
                    double difference = ColorDifferencePercentage(image[i, j], averageColor);

                    if (difference < thresholdPercentage)
                    {
                        image[i, j] = Color.White;
                    }
                }
            }

            return image;
        }

        public static void ClearPixels(Color[,] image, List<Color> colors, double thresholdPercentage)
        {
            for (int i = 0; i < image.GetLength(0); i++)
            {
                for (int j = 0; j < image.GetLength(1); j++)
                {
                    foreach (var color in colors)
                    {
                        double difference = ColorDifferencePercentage(image[i, j], color);
                        if (difference < thresholdPercentage)
                        {
                            image[i, j] = Color.White;
                        }
                    }
                }
            }
        }
    }
}

