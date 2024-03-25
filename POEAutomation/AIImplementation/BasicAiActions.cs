using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using POEAutomation.Areas;
using POEAutomation.Areas.TownAreas;
using System;
using System.Drawing;
using System.IO;
using System.Threading;

namespace POEAutomation.AIImplementation
{
    public class BasicAiActions
    {
        public IImageConfigurationResolution ImageConfiguration;

        public BasicAiActions(IImageConfigurationResolution imageConfiguration)
        {
            ImageConfiguration = imageConfiguration;
        }

        public void LevelUpGems()
        {
            int counter = 0;
            bool isFound = true;
            while (isFound && counter < 10)
            {
                isFound = ImageConfiguration.GemLevelUpPlusIcon.ClickOnImage();
                counter++;
            }
        }

        public bool WaitUntilOutOfTownWillLoad()
        {
            bool IsOutOfTown = false;
            int tries = 0;
            while (IsOutOfTown != true && tries <= 10)
            {
                IsOutOfTown = CheckIfInOrOutOfTown();
                Thread.Sleep(500);
                tries++;
            }
            return IsOutOfTown;
        }

        public bool WaitUntilInTown()
        {
            int tries = 0;
            bool IsInTown = false;
            while (IsInTown != true && tries < 10)
            {
                IsInTown = CheckIfInOrOutOfTown();
                if (IsInTown != true)
                    Thread.Sleep(500);
                else
                    return true;
                tries++;
            }
            return false;
        }

        public bool WaitUntilOutOfTown()
        {
            int tries = 0;
            bool IsOutOfTown = false;
            while (IsOutOfTown != true && tries < 10)
            {

                IsOutOfTown = CheckIfInOrOutOfTown();
                if (IsOutOfTown != true)
                    Thread.Sleep(500);
                else
                    return true;
                tries++;
            }
            return false;
        }

        public bool CheckIfInOrOutOfTown()
        {
            Color[,] ThaScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            bool IsLoadingSCreenAppeared = WaitForLoadingScreen(ThaScreenImage);
            if (IsLoadingSCreenAppeared == true)
                ThaScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            return ImageConfiguration.RFInTown.CheckIfImageAppear(ThaScreenImage);
        }

        public bool WaitForLoadingScreen(Color[,] ThaScreenImage)
        {
            int countloadingtries = 0;
            bool IsLoadingScreenAppeared = false;
            while (ImageConfiguration.LoadingScreenLocation.CheckIfImageAppear(ThaScreenImage) && countloadingtries < 15000)
            {
                ThaScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                IsLoadingScreenAppeared = true;
                countloadingtries++;
                if (countloadingtries > 14000)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Stuck on Loading screen" + Environment.NewLine);
                    throw new Exception("Stuck on Loading screen");
                }
            }

            return IsLoadingScreenAppeared;
        }

        public bool VendorSelectSellItems()
        {
            bool isfound = ImageConfiguration.HideOutVendorSellItems.ClickOnImage();

            Thread.Sleep(2000);

            isfound = ImageConfiguration.AccepTradeWindowtBtn.CheckIfImageAppear();
            if (!isfound)
                isfound = ImageConfiguration.AccepTradeWindowtBtn.CheckIfImageAppearFullscreen();

            return isfound;
        }

        public bool CheckIfDestroyBtnAppearedAndClickOnIt()
        {
            bool IsBtnVisible = true;
            while (IsBtnVisible == true)
            {
                IsBtnVisible = ImageConfiguration.DestroyItemBtn.ClickOnImage();
                if (IsBtnVisible)
                    Thread.Sleep(100);
            }

            return false;
        }

        public void OpenChestIfExist(Color[,] ThaScreenImage, Color[,] Chest)
        {

            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                Point ChestLocation = ImageAnalyzer.CheckIfDarkAndWhitePixelsAreMatchingInScreen(new object[] { ThaScreenImage, Chest });
                if (ChestLocation.X != -1 && ChestLocation.Y != -1)
                {
                    InvokeAndGetItem("CheckIfDarkAndWhitePixelsAreMatchingInScreen", Chest, 23, 6);
                }
            }
        }

        public void CheckAndPickItemIfExistBasedOnGreenRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                Point ItemLocation = ImageAnalyzer.FindGreenRowInImage(new object[] { NewScreenImage });
                //Pick it
                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    InvokeAndGetItem("FindGreenRowInImage", new Color[1, 1], 70, 5);
            }
        }

        public void CheckAndPickItemIfExistBasedOnGoldRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                Point ItemLocation = ImageAnalyzer.FindGoldRowInImage(new object[] { NewScreenImage });

                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    OpenBoxAndKillMobs("FindGoldRowInImage");
            }
        }

        public void CheckAndPickItemIfExistBasedOnPurpleRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindPurpleRowInImage(new object[] { NewScreenImage });

                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    OpenBoxAndKillMobs("FindPurpleRowInImage");
            }
        }

        public void CheckAndPickItemIfExistBasedOnGrayRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindGrayRowInImage(new object[] { NewScreenImage });

                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    OpenBoxAndKillMobs("FindGrayRowInImage");
            }
        }

        public void OpenBoxAndKillMobs(string MethodeName)
        {
            if (Program.IgnoreBoxes != true)
            {
                Program.IsSomethingFound = true;
                bool IsBoxStillOpen = true;
                for (int i = 0; i < 15; i++)
                {
                    object[] ObjsToPass = new object[] { ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen()) };
                    Point ItemLocation = (Point)typeof(ImageAnalyzer).GetMethod(MethodeName).Invoke(new ImageAnalyzer(), new object[] { (object)ObjsToPass });

                    if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                        MouseActions.ClickOnPoint(ItemLocation.Y + 130, ItemLocation.X + 5);
                    else
                        IsBoxStillOpen = false;
                    Thread.Sleep(200);
                }

                if (IsBoxStillOpen == true)
                    StartChecstRootin();
                if (IsBoxStillOpen == true)
                    Program.CountBoxLoopTries++;

                if (Program.CountBoxLoopTries > 4)
                {
                    Program.IsSomethingFound = false;
                    Thread.Sleep(25000);
                    Program.IgnoreBoxes = false;
                    Program.CountBoxLoopTries = 0;
                }
                Program.IsSomethingFound = false;
            }
        }

        [STAThread]
        public void InvokeAndGetItem(string MethodeName, Color[,] ImageToSearch, int Yaddon, int Xaddon)
        {

            Point ItemLocation = new Point(0, 0);
            int tries = 0;
            if (!Program.IsPickItemBlocked)
            {
                Program.IsSomethingFound = true;
                while (ItemLocation.X != -1 && ItemLocation.Y != -1 && tries < 40)
                {
                    Color[,] FreshScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    object[] ObjsToPass = new object[] { FreshScreen, ImageToSearch };
                    ItemLocation = (Point)typeof(ImageAnalyzer).GetMethod(MethodeName).Invoke(new ImageAnalyzer(), new object[] { (object)ObjsToPass });
                    if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                        MouseActions.ClickOnPoint(ItemLocation.Y + Yaddon, ItemLocation.X + Xaddon);
                    tries++;
                    Thread.Sleep(150);
                }
                Program.IsSomethingFound = false;
                if (tries >= 40)
                {
                    int ItemsAmountInInventory = Handlers.Inventory.OpenGetAMountOfItemsInInventoryAndClose();
                    if (ItemsAmountInInventory >= 24)
                    {
                        Console.WriteLine("Tries Higher than 40, Inventory full, will go to town to empty stash: ");
                        Program.IsTooManyPicks = true;
                        Program.IsPickItemBlocked = true;
                        Thread.Sleep(10000);
                    }
                    else
                    {
                        Console.WriteLine("Tries Higher than 40, Inventory emtpy, will continue without pick items for 9sec: ");
                        StopPickingItemsForAFewSec(9);
                    }
                    tries = 0;
                    Program.NumberPicksInARow = 0;
                }
            }
        }

        public void StartChecstRootin()
        {
            Thread.Sleep(500);
            Movement.StepNorth();
            Thread.Sleep(500);
            Movement.StepEast();
            Thread.Sleep(500);
            Movement.StepSouth();
            Thread.Sleep(500);
            Movement.StepWest();
            Thread.Sleep(500);
            Movement.StepWest();
            Thread.Sleep(500);
            Movement.StepSouth();
            Thread.Sleep(500);
        }

        public static bool HideOutClickOnStash(Color[,] StashImg, Color[,] StashVerification)
        {
            bool Isok = false;
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool IsStashok = StashHandle.OpenStash(StashImg, StashVerification, 0, NewScreenImage.GetLength(0), 0, NewScreenImage.GetLength(1));
            //Console.WriteLine(DateTime.Now + " |OpenStash Done bool result = " + IsStashok);
            return Isok;
        }

        public void StopPickingItemsForAFewSec(int SleepSecTime)
        {
            //Program.IsTooManyPicks = true;
            Program.IsPickItemBlocked = true;
            Thread.Sleep(SleepSecTime * 1000);
            Program.IsPickItemBlocked = false;
            //Program.IsTooManyPicks = false;
        }

        public bool OpenPortal()
        {
            bool IsPortalFound = false;
            Handlers.Inventory.OpenInventory();
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImage(ScreenImage, ImageConfiguration.PortalScrollImg);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                IsPortalFound = true;
            MouseActions.RightClickOnPoint(MapLocation);
            Thread.Sleep(200);
            Handlers.Inventory.CloseInventory();
            Thread.Sleep(500);
            return IsPortalFound;
        }

        public bool EnterPortal()
        {
            //Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            return ImageConfiguration.bloodAqueductPortalToSarnLocation.ClickOnImage();
        }

        public bool WaitUntilTownWillLoad()
        {
            bool IsInTown = false;
            int tries = 0;
            while (IsInTown != true && tries <= 10)
            {
                IsInTown = CheckIfInOrOutOfTown();
                Thread.Sleep(500);
                tries++;
            }
            return IsInTown;
        }



    }
}
