using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using ManaFistBooster;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas.Abstraction;
using POENotifications;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POEAutomation.Areas.TownAreas
{
    public class Sarn : TownAreaBase
    {
        public HideOut HideOut;

        public Sarn(BasicAiActions basicAi, IImageConfigurationResolution imageConfiguration, ClientHandler clientHandler) : base(basicAi, imageConfiguration, clientHandler)
        {
        }



        public bool SarnClickOnVendor()
        {
            MouseActions.ClickOnPoint(1100, 250);
            Thread.Sleep(2000);
            MouseActions.ClickOnPoint(750, 200);
            Thread.Sleep(2000);
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            bool isFound = ImageConfiguration.VendorHargan.CheckIfImageAppear(ScreenImage);
            if (!isFound)
            {
                return false;
            }

            ImageConfiguration.VendorHargan.ClickOnImage();
            Thread.Sleep(2000);
            return true;
        }

        public bool EnterSarnPortal()
        {
            bool IsPortalFound = false;
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.SarnPortalImg, 100, 950, 100, 1550);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                IsPortalFound = true;
            else
                return false;
            int TriesToEnterPortal = 0;
            while (MapLocation.X != -1 && MapLocation.Y != -1 && TriesToEnterPortal < 5)
            {
                if (!BasicAi.CheckIfInOrOutOfTown())
                    MouseActions.ClickOnPoint(MapLocation);
                Thread.Sleep(200);

                ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.SarnPortalImg, 100, 950, 100, 1550);
                TriesToEnterPortal++;
            }
            if (TriesToEnterPortal > 4)
                return false;

            bool IsInTown = BasicAi.WaitUntilTownWillLoad();
            return IsPortalFound && IsInTown;
        }

        public bool GoToSarnAndOpenStash()
        {
            BasicAi.OpenPortal();
            bool IsInTown = EnterSarnPortal();
            if (IsInTown == false)
                return false;
            //Go near Stash
            MouseActions.ClickOnPoint(300, 400);
            Thread.Sleep(3000);

            return ImageConfiguration.Stash.ClickOnImage();
        }

        public bool EnterPortalInSarn()
        {
            bool isPortalClicked = ImageConfiguration.InSarnTextInTownLocation.ClickOnImage();
            if (!isPortalClicked)
                isPortalClicked = ImageConfiguration.InSarnTextInTownLocation.ClickOnImageFullscreen();

            Thread.Sleep(2000);
            return isPortalClicked;
        }

        public bool CheckifInTown()
        {
            SendKeys.SendWait("{TAB}");
            Thread.Sleep(200);
            MouseActions.SetCursorPos(600, 600);
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            SendKeys.SendWait("{TAB}");

            return ImageConfiguration.SarnTextTabLocation.CheckIfImageAppear(NewScreenImage);
        }

        public override bool ClickOnVendor()
        {
            throw new NotImplementedException();
        }
    }
}
