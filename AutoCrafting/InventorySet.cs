using ImageProcessing;
using Logistic;
using ORBS;
using System;
using System.Drawing;

namespace AutoCrafting
{
    public class InventorySet
    {
        Color[,] Screen;

        public OrbVisual Stash;

        public InventorySet(string pathToImages)
        {
            Stash = new OrbVisual("Stash", $@"{pathToImages}\IsStashOpenVerification.jpg");
        }

        public bool GetOrbsAndItemToInventory(StashHandler stashHandler, OrbVisual item, OrbVisual Alt, OrbVisual Aug)
        {
            return GetOrbsFromStash(stashHandler, Alt, Aug, false);

            //if (GetOrbsFromStash(stashHandler, Alt, Aug, false))
            //{
            //    OpenTab(stashHandler, "ItemsToCraftTab");
            //    return GetOrbFromLocation(item, Logistic.Enums.ScreenTypes.stash);
            //}
            //return false;
        }

        public bool GetOrbsFromStash(StashHandler stashHandler, OrbVisual Alt, OrbVisual Aug, bool isReturnOrbFirst)
        {
            OpenTab(stashHandler, "CurrencyTab");
            Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            if (isReturnOrbFirst)
                MoveItemToInventoryOrStash(Alt, Aug);
            bool isAltFound = GetOrbFromLocation(Alt, Logistic.Enums.ScreenTypes.stash);
            bool isAugFound = GetOrbFromLocation(Aug, Logistic.Enums.ScreenTypes.stash);
            if (isAltFound && isAugFound != true)
                Console.WriteLine("isAltFound or isAugFound was not found");
            return isAltFound && isAugFound;
        }

        public bool PutCraftedItemInTabAndReturnOrbsLocation(StashHandler stashHandler, OrbVisual item, OrbVisual Alt, OrbVisual Aug)
        {
            OpenTab(stashHandler, "CraftedItemsTab");
            Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(item.LocationPoint);
            OpenTab(stashHandler, "CurrencyTab");
            Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            GetOrbFromLocation(Alt, Logistic.Enums.ScreenTypes.inventory);
            GetOrbFromLocation(Aug, Logistic.Enums.ScreenTypes.inventory);
            return true;
        }

        public bool GetOrbFromLocation(OrbVisual Orb, Logistic.Enums.ScreenTypes searchLocationTypein)
        {
            Orb.LocationPoint = GetPossition(Screen, Orb.ItemMatrix, searchLocationTypein);
            if (ImageAnalyzer.CheckIfPointSuccessfull(Orb.LocationPoint) == false)
                return false;
            Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(Orb.LocationPoint);
            return true;
        }

        //public bool GetOrbFromStash(OrbVisual Orb, Color[,] Screen, Logistic.Enums.ScreenTypes a)
        //{
        //    Orb.LocationPoint = GetPossition(Screen, Orb.ItemMatrix);
        //    if (ImageAnalyzer.CheckIfPointSuccessfull(Orb.LocationPoint) == false)
        //        return false;
        //    Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(Orb.LocationPoint);
        //}

        public void MoveItemToInventoryOrStash(OrbVisual AltOrb, OrbVisual AugOrb)
        {
            AltOrb.MoveItemToInventoryOrStash();
            AugOrb.MoveItemToInventoryOrStash();
        }

        public Point GetPossition(Color[,] globalScreen, Color[,] itemMatrix, Logistic.Enums.ScreenTypes searchLocationTypein)
        {
            if (searchLocationTypein == Logistic.Enums.ScreenTypes.stash)
                return ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(globalScreen, itemMatrix, 0.9, 100, 770, 0, 600);
            else if (searchLocationTypein == Logistic.Enums.ScreenTypes.inventory)
                return ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(globalScreen, itemMatrix, 0.9, 550, 820, 1070, 1680);
            return new Point(-1, -1);
        }

        public void OpenTab(StashHandler stashHandler, string stashName)
        {
            if (VerifyStashOpen())
            {
                switch (stashName)
                {
                    case "CurrencyTab":
                        stashHandler.OpenStashPage(0);
                        break;
                    case "ItemsToCraftTab":
                        stashHandler.OpenStashPage(7);
                        break;
                    case "CraftedItemsTab":
                        stashHandler.OpenStashPage(8);
                        break;
                    default:
                        break;
                }
                Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            }
        }

        public bool VerifyStashOpen()
        {
            return ImageAnalyzer.CheckIfPointSuccessfull(Stash.LocationPoint);
        }
    }
}
