using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation.SideWorkAI
{
    public class MapItemHandler
    {
        public static void GetMapFromInventory(Color[,] BitchMapItemImg, Color[,] StashDropDownImage)
        {
            //w1000 h500
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(ScreenImage, BitchMapItemImg, 0.95, 1085, 1550, 559, 1000);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(100);
        }

        public static void ClickActivateMapDevice(Color[,] InMapDeviceActivationBtnImg)
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(ScreenImage, InMapDeviceActivationBtnImg, 300, 700, 400, 900);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(100);
        }

        public static void EnterMap(Color[,] InMapDeviceActivationBtnImg)
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, InMapDeviceActivationBtnImg, 0.9);
            MouseActions.ClickOnPoint(MapLocation);
            Thread.Sleep(100);
        }

        public static void GetMapToInventory(Color[,] BitchMapItemImg, Color[,] StashDropDownImage)
        {
            StashHandle.OpenStushesListAndScrollDown(StashDropDownImage);
            StashHandle.SelectStushMouseClick(-1);
            Thread.Sleep(2000);
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, BitchMapItemImg, 0.98, 0, 600, 170, 750);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(200);
            StashHandle.ExitStash();
        }

    }
}
