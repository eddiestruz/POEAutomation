using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageProcessing.Interfaces
{
    interface IWaitForImageAndClick
    {
        Color[,] ImgMatrix { get; set; }
        Point Location { get; set; }
        Color[,] ImgMatrixNeedsToAppearFirst { get; set; }
        ImageBorders ImageAppearanceBorders { get; set; }
        bool WaitThenClickOnImage(int TimeOutInSeconds);
        bool WaitForImageToAppear(int TimeOutInSeconds);
        //bool WaitForImageToAppearIgnoreDark(int TimeOutInSeconds);
        Point WaitForImageToAppearPoint(int TimeOutInSeconds);
        bool CheckIfImageAppear();
        bool ClickOnImage();
        bool ClickOnImage(int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd);
        //bool ClickOnImageIgnoreDark();
        //bool ClickOnImageIgnoreDark(int WidthStart, int WidthEnd, int HieghtStart, int HieghtEnd);

        void AddAdonsToClick(int widthAddon, int hieghtAddon);
    }

}
