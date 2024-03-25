using ImageProcessing.ImagesConfig;
using MouseAndKeyBoardActions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ImageProcessing.Interfaces
{
    public abstract class WaitForImageAndClick : IWaitForImageAndClick
    {
        public ImageBorders ImageAppearanceBorders { get; set; }
        public Color[,] ImgMatrix { get; set; }
        public Point Location { get; set; }
        int WidthAddon = 0;
        int HieghtAddon = 0;

        private string m_ImageName;

        public Color[,] ImgMatrixNeedsToAppearFirst { get; set; }


        //public WaitForImageAndClick(string imageName)
        //{
        //    Color[,] imgMatrix = configuration.LoadImage(imageName);

        //    ImageAppearanceBorders = new ImageBorders();
        //    ImgMatrix = imgMatrix;
        //    ImgMatrixNeedsToAppearFirst = ImgMatrix;
        //    ImageAppearanceBorders.WidthStart = 0;
        //    ImageAppearanceBorders.WidthEnd = 1920;
        //    ImageAppearanceBorders.HieghtStart = 0;
        //    ImageAppearanceBorders.HieghtEnd = 1080;
        //}


        public WaitForImageAndClick(string imageName, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            Color[,] imgMatrix = ImageAnalyzer.GetImage(Environment.CurrentDirectory + @"\Data\Images\" + imageName);

            ImageAppearanceBorders = new ImageBorders();
            ImgMatrix = imgMatrix;
            ImgMatrixNeedsToAppearFirst = ImgMatrix;
            ImageAppearanceBorders.WidthStart = WidthStart;
            ImageAppearanceBorders.WidthEnd = WidthEnd;
            ImageAppearanceBorders.HieghtStart = HieghtStart;
            ImageAppearanceBorders.HieghtEnd = HieghtEnd;

            m_ImageName = imageName;
        }

        public WaitForImageAndClick(Color[,] imgMatrix)
        {
            ImageAppearanceBorders = new ImageBorders();
            ImgMatrix = imgMatrix;
            ImgMatrixNeedsToAppearFirst = ImgMatrix;
            ImageAppearanceBorders.WidthStart = 0;
            ImageAppearanceBorders.WidthEnd = 1920;
            ImageAppearanceBorders.HieghtStart = 0;
            ImageAppearanceBorders.HieghtEnd = 1080;
        }

        public WaitForImageAndClick(Color[,] imgMatrix, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            ImageAppearanceBorders = new ImageBorders();
            ImgMatrix = imgMatrix;
            ImgMatrixNeedsToAppearFirst = ImgMatrix;
            ImageAppearanceBorders.WidthStart = WidthStart;
            ImageAppearanceBorders.WidthEnd = WidthEnd;
            ImageAppearanceBorders.HieghtStart = HieghtStart;
            ImageAppearanceBorders.HieghtEnd = HieghtEnd;
        }

        public WaitForImageAndClick(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst)
        {
            ImageAppearanceBorders = new ImageBorders();
            ImgMatrix = imgMatrix;
            ImgMatrixNeedsToAppearFirst = imgMatrixNeedsToAppearFirst;
            ImageAppearanceBorders.WidthStart = 0;
            ImageAppearanceBorders.WidthEnd = 1920;
            ImageAppearanceBorders.HieghtStart = 0;
            ImageAppearanceBorders.HieghtEnd = 1080;
        }
        public WaitForImageAndClick(Color[,] imgMatrix, Color[,] imgMatrixNeedsToAppearFirst, int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            ImageAppearanceBorders = new ImageBorders();
            ImgMatrix = imgMatrix;
            ImgMatrixNeedsToAppearFirst = imgMatrixNeedsToAppearFirst;
            ImageAppearanceBorders.WidthStart = WidthStart;
            ImageAppearanceBorders.WidthEnd = WidthEnd;
            ImageAppearanceBorders.HieghtStart = HieghtStart;
            ImageAppearanceBorders.HieghtEnd = HieghtEnd;
        }

        public virtual bool WaitThenClickOnImage(int TimeOutInSeconds)
        {
            bool isImgFound = WaitForImageToAppear(TimeOutInSeconds);
            if (isImgFound)
            {
                MouseActions.ClickOnPoint(Location);
                return true;
            }
            return false;
        }

        public virtual bool WaitForImageToAppear(int TimeOutInSeconds)
        {
            return WaitForImageToAppear(TimeOutInSeconds, 0.9);
        }

        /// <summary>
        /// Function run about 250-400ms, i.e TimeOutInSeconds = 3 will take 1.4sec
        /// </summary>
        public virtual bool WaitForImageToAppear(int TimeOutApproximate, double similarity)
        {
            //Function run about 250-400ms, i.e TimeOutInSeconds = 3 will take 1.4sec
            // Also Depends where it seach on full or part of the screen
            int counter = 0;
            while (counter <= TimeOutApproximate)
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Location = ImageAnalyzer.FindImageInImageMatchPercent(Screen, ImgMatrixNeedsToAppearFirst, similarity, ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
                if (Location.X != -1 && Location.Y != -1)
                {
                    Location = new Point(Location.X + this.HieghtAddon, Location.Y + this.WidthAddon);
                    return true;
                }
                counter++;
                if (counter <= TimeOutApproximate * 10)
                    Thread.Sleep(100);

            }
            return false;
        }

        public virtual bool WaitForImageToAppearIgnoreDark(int TimeOutApproximate, double similarity)
        {
            //Function run about 250-400ms, i.e TimeOutInSeconds = 3 will take 1.4sec
            // Also Depends where it seach on full or part of the screen
            int counter = 0;
            while (counter <= TimeOutApproximate)
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Location = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, ImgMatrixNeedsToAppearFirst, similarity, ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
                if (Location.X != -1 && Location.Y != -1)
                {
                    Location = new Point(Location.X + this.HieghtAddon, Location.Y + this.WidthAddon);
                    return true;
                }
                counter++;
                if (counter <= TimeOutApproximate * 10)
                    Thread.Sleep(100);

            }
            return false;
        }
        /// <summary>
        /// Function run about 250-400ms, i.e TimeOutInSeconds = 3 will take 1.4sec
        /// </summary>
        public virtual Point WaitForImageToAppearPoint(int TimeOutInSeconds)
        {
            int counter = 0;
            while (counter <= TimeOutInSeconds)
            {
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Location = ImageAnalyzer.FindImageInImageMatchPercent(Screen, ImgMatrixNeedsToAppearFirst, 0.9, ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
                if (Location.X != -1 && Location.Y != -1)
                    return new Point(Location.X + this.HieghtAddon, Location.Y + this.WidthAddon);

                counter++;
                if (counter <= TimeOutInSeconds * 10)
                    Thread.Sleep(100);
            }
            //File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues find stash, count higher than 5 " + Environment.NewLine);
            return new Point(-1, -1);
        }

        public virtual Point WaitForImageToAppearPoint(Color[,] Screen)
        {
            Location = ImageAnalyzer.FindImageInImageMatchPercent(Screen, ImgMatrixNeedsToAppearFirst, 0.9, ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
            if (Location.X != -1 && Location.Y != -1)
                return new Point(Location.X + this.HieghtAddon, Location.Y + this.WidthAddon);
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |issues find stash, count higher than 5 " + Environment.NewLine);
            return new Point(-1, -1);
        }

        public void AddAdonsToClick(int hieghtAddon, int widthAddon)
        {
            HieghtAddon = hieghtAddon;
            WidthAddon = widthAddon;
        }

        public bool CheckIfImageAppear()
        {
            return WaitForImageToAppear(0);
        }

        public bool CheckIfImageAppear(double similarity)
        {
            return WaitForImageToAppear(0, similarity);
        }

        public bool CheckIfImageAppear(Color[,] Screen)
        {
            Point Location = WaitForImageToAppearPoint(Screen);
            if (Location.X != -1 && Location.Y != -1)
                return true;
            return false;
        }

        public bool CheckIfImageAppearFullscreen()
        {
            return CheckIfImageAppear(ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
        }

        public bool CheckIfImageAppear(int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            ImageAppearanceBorders.WidthStart = WidthStart;
            ImageAppearanceBorders.WidthEnd = WidthEnd;
            ImageAppearanceBorders.HieghtStart = HieghtStart;
            ImageAppearanceBorders.HieghtEnd = HieghtEnd;

            return CheckIfImageAppear();
        }

        public bool ClickOnImage()
        {
            return WaitThenClickOnImage(0);
        }

        public bool DoubleClickOnImage(int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            bool isClickedOk = ClickOnImage(WidthStart, WidthEnd, HieghtStart, HieghtEnd);
            Thread.Sleep(50);
            return isClickedOk & ClickOnImage(WidthStart, WidthEnd, HieghtStart, HieghtEnd);
        }

        public bool ClickOnImageFullscreen()
        {
            return ClickOnImage(ImageAppearanceBorders.WidthStart, ImageAppearanceBorders.WidthEnd, ImageAppearanceBorders.HieghtStart, ImageAppearanceBorders.HieghtEnd);
        }

        public bool ClickOnImage(int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd)
        {
            if (ImageAppearanceBorders == null)
                ImageAppearanceBorders = new ImageBorders();

            ImageBorders temp = ImageAppearanceBorders;
            ImageAppearanceBorders.WidthStart = WidthStart;
            ImageAppearanceBorders.WidthEnd = WidthEnd;
            ImageAppearanceBorders.HieghtStart = HieghtStart;
            ImageAppearanceBorders.HieghtEnd = HieghtEnd;

            bool isClickedOk = WaitThenClickOnImage(0);
            ImageAppearanceBorders = temp;
            return isClickedOk;
        }
    }
}
