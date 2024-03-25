using ImageProcessing.ImagesConfig.Abstactrion;
using MouseAndKeyBoardActions;
using System;
using System.Threading;

namespace POEAutomation.Areas.TownAreas.Abstraction
{
    public abstract class WayPointWorldMenu
    {
        public IImageConfigurationResolution ImageConfiguration;

        public WayPointWorldMenu(IImageConfigurationResolution imageConfiguration)
        {
            ImageConfiguration = imageConfiguration;
        }

        public void OnWorldMapPressOnAct8()
        {
            MouseActions.ClickOnPoint(ImageConfiguration.Points.OnWorldMapAct8);
            Thread.Sleep(1000);
        }

        public void OnWorldMapPressOnAct9()
        {
            MouseActions.ClickOnPoint(ImageConfiguration.Points.OnWorldMapAct9);
            Thread.Sleep(500);
            MouseActions.ClickOnPoint(ImageConfiguration.Points.OnWorldMapAct9);
            Thread.Sleep(500);
        }

        public void OnWorldMapPressOnPart2()
        {
            KeysPressing.ReleaseCtrlUp();
            MouseActions.ClickOnPoint(ImageConfiguration.Points.OnWorldMapPart2);
            Thread.Sleep(1000);
        }

        public bool ClickOnNewInstance()
        {
            bool IsBtnFound = false;
            int tries = 0;
            while (IsBtnFound != true && tries < 10)
            {
                MouseActions.SetCursorPosProtected(770, 770);
                Thread.Sleep(300);

                IsBtnFound = ImageConfiguration.NewInstanceBtn.ClickOnImage();
                tries++;
            }

            return IsBtnFound;
        }

        public void ClickOnBloodEquadact()
        {
            KeysPressing.PressCtrlDown();
            MouseActions.ClickOnPoint(ImageConfiguration.Points.onWorldMapBloodEquadact);
            KeysPressing.ReleaseCtrlUp();

            Thread.Sleep(500);
        }

        public void OnWorldMapClickOnSarn()
        {
            KeysPressing.ReleaseCtrlUp();
            MouseActions.ClickOnPoint(ImageConfiguration.Points.onWorldMapSarn);
            Thread.Sleep(1000);
            MouseActions.ClickOnPoint(ImageConfiguration.Points.onWorldMapSarn);
        }

        //public bool OpenNewInstance()
        //{
        //    bool IsNewInstanceStarted = false;
        //    int Tries = 0;
        //    Thread.Sleep(500);

        //    while (IsNewInstanceStarted != true && Tries < 5)
        //    {
        //        IsNewInstanceStarted = ClickOnNewInstance();
        //        if (IsNewInstanceStarted != true)
        //        {
        //            Tries++;
        //            Thread.Sleep(2000);
        //        }
        //        else
        //            return true;
        //    }
        //    return false;
        //}

        public bool GoToHideOutAndClickOnWayPoint()
        {
            Console.WriteLine(DateTime.Now + " | Starting New Instance");
            GoToHideOut();

            bool isOk = ClickOnWayPoint();
            Thread.Sleep(1000);
            return isOk;
        }

        public void GoToHideOut()
        {
            Logistic.PoeActions.GoToHideOut();
            Thread.Sleep(10000);
        }

        public void GoToDelve()
        {
            Logistic.PoeActions.GoToDelve();
            Thread.Sleep(10000);
        }

        public bool ClickOnWayPoint()
        {
            bool isfound = ImageConfiguration.WayPoint.ClickOnImage();

            //MouseActions.ClickOnPoint(ImageConfiguration.Points.WayPointAfterEnterArea);
            Thread.Sleep(2000);
            return isfound;
        }
    }
}
