using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas.Abstraction;
using POENotifications;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading;

namespace POEAutomation.Areas.TownAreas
{
    public class HighGate : TownAreaBase
    {
        public HighGate(BasicAiActions basicAi, IImageConfigurationResolution imageConfiguration, ClientHandler clientHandler) : base(basicAi, imageConfiguration, clientHandler)
        {
        }

        public bool HighGateDoStashActions(StashHandler stashHandler)
        {
            List<Handlers.Item> ItemList = Handlers.Inventory.EmptyInventoryItemsToStushes(stashHandler, ImageConfiguration.StashVerification);
            Handlers.Inventory.IdentifyItems(ItemList);
            bool IsOK = Handlers.Inventory.VerifyStashStillOpen(ImageConfiguration.StashVerification);
            if (IsOK)
            {
                StashHandle.ExitStash();
                IsOK = HighGateSelectSellAtVendor();
                if (IsOK == true)
                {
                    Handlers.Inventory.SellItems(ItemList);
                }
            }
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Stash Actions Done | IsOK=" + IsOK + Environment.NewLine);

            return IsOK;
        }

        public bool HighGateSelectSellAtVendor()
        {
            bool IsOK;
            HighGateClickOnVendor();
            IsOK = BasicAi.VendorSelectSellItems();
            return IsOK;
        }

        public bool HighGateClickOnVendor()
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool isfound = ImageConfiguration.VendorPetrusAndVanja.CheckIfImageAppear(ScreenImage);
            if (!isfound)
                return false;

            ImageConfiguration.VendorPetrusAndVanja.ClickOnImage();
            Thread.Sleep(3000);
            return true;
        }

        public bool HighGateFindAndOpenStush()
        {
            GoNearStashFromEnteranceInHighGate();

            bool Isok = ImageConfiguration.Stash.ClickOnImage();
            Thread.Sleep(3000);

            if (Isok)
                return ImageConfiguration.StashVerificationLocation.CheckIfImageAppear();

            return Isok;
        }

        public void GoNearStashFromEnteranceInHighGate()
        {
            Movement.StepWest();
            Thread.Sleep(3000);
            Movement.StepWest();
            Thread.Sleep(3000);
            Movement.StepNorth();
            Thread.Sleep(3000);
        }

        public bool EnterTownIfReachedGate(Color[,] NewScreenImage, double SimiliarityPercent, int FromW, int ToW, int FromH, int ToH)
        {
            Color[,] HighGate = ImageAnalyzer.GetImage(@"HighGate.jpg");
            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGate, SimiliarityPercent, FromW, ToW, FromH, ToH);
            if (Location.X != -1 && Location.Y != -1)
            {
                MouseActions.ClickOnPoint(Location.Y + 390, Location.X - 307);
                //MouseActions.ClickOnPoint(Location);
                Thread.Sleep(600);
                return true;
            }
            return false;
        }

        public bool ReachWPInTownFromAnywhereAndStartNEwInstance()
        {
            bool IsOk = ReachWPInTownFromAnywhere();
            Thread.Sleep(1000);
            if (IsOk == true)
                IsOk = OpenBloodEqueducNewInstance();

            return IsOk;
        }

        public bool OpenBloodEqueducNewInstance()
        {
            GoToDelve();

            ClickOnWayPoint();
            Thread.Sleep(3000);

            OnWorldMapPressOnPart2();
            OnWorldMapPressOnAct9();

            bool IsAllOK = false;
            int countTries = 0;
            while (!IsAllOK && countTries < 5)
            {
                ClickOnBloodEquadact();
                IsAllOK = ClickOnNewInstance();
                countTries++;
                Thread.Sleep(1000);
            }

            Thread.Sleep(5000); //Wait for Loading

            IsAllOK = AreaOpenedSucessfully("You have entered The Blood Aqueduct");

            return IsAllOK;
        }

    
        public static bool ReachWPInTownFromAnywhere()
        {
            Console.WriteLine(DateTime.Now + " | ReachWPInTownFromAnywhere Activated");

            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //Go to uper location of town
            Movement.GoNorth(7);
            //Go to rightest uper location
            Movement.GoEast(13);
            //start moving forward low left-where the WP should be
            Movement.GoSouthWestAbove(7);
            //move a bit higher than low-left
            Movement.StepSouthWestAbove();
            Point LocationWP = new Point(-1, -1);
            int counter = 0;
            //Go step by step and search the WP
            while (LocationWP.X == -1 && LocationWP.Y == -1 && counter < 20)
            {

                NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                LocationWP = ImageAnalyzer.CheckIfImageIsWInRange(NewScreenImage, 280, 800, 520, 720);

                if (LocationWP.X == -1 && LocationWP.Y == -1)
                {
                    Movement.StepSouthWest();
                }
                counter++;
            }
            MouseActions.ClickOnPoint(LocationWP);
            Thread.Sleep(1000);
            //Click on WP again
            NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            LocationWP = ImageAnalyzer.CheckIfImageIsWInRange(NewScreenImage, 280, 800, 520, 1200);
            MouseActions.ClickOnPoint(LocationWP);
            Thread.Sleep(3000);

            Console.WriteLine(DateTime.Now + " | ReachWPInTownFromAnywhere Was Done");
            if (LocationWP.X != -1 && LocationWP.Y != -1)
                return true;
            return false;
        }

        public override bool ClickOnVendor()
        {
            throw new NotImplementedException();
        }
    }
}
