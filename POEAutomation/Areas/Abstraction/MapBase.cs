using ImageProcessing.ImagesConfig.Abstactrion;
using ManaFistBooster;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POEAutomation.Areas.Abstraction
{
    public abstract class MapBase : AreaBase
    {
        public MapBase(Build charBuild, BasicAiActions basicAi, HideOut hideOut, IImageConfigurationResolution imageConfiguration, PoeProccessHandler poeProccessHandler) : base(charBuild, basicAi, hideOut, imageConfiguration, poeProccessHandler)
        {

        }

        public void StartNewMap(Color[,] StashVerification, Color[,] BitchMapItemImg, Color[,] StashDropDownImage, Color[,] MapDeviceImg, Color[,] InMapDeviceActivateBtnImg, Color[,] BitchNameImg)
        {
            //    Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //    bool IsStashFound = AI.HideOutClickOnStash(image.StashImg, StashVerification);
            //    Thread.Sleep(1000);
            //    AI.GetMapToInventory(BitchMapItemImg, StashDropDownImage);
            //    Thread.Sleep(100);
            //    NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //    Point MapDeviceLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage, MapDeviceImg, 0.9);
            //    if (MapDeviceLocation.X != -1 && MapDeviceLocation.Y != -1)
            //        MouseActions.ClickOnPoint(MapDeviceLocation);
            //    else
            //        throw new Exception("Map Device wasnt found");
            //    Thread.Sleep(2000);
            //    AI.GetMapFromInventory(BitchMapItemImg, StashDropDownImage);
            //    AI.ClickActivateMapDevice(InMapDeviceActivateBtnImg);
            //    Thread.Sleep(5000);
            //    AI.EnterMap(BitchNameImg);
        }
    }
}
