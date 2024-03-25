using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ImageProcessing;
using MouseAndKeyBoardActions;
using System.Threading;
using Logistic;

namespace ORBS
{
    public class CraftingItem
    {
        public OrbVisual Item;
        public OrbVisual AltOrb = new OrbVisual("Alt", @"Orbs\AltOrb.jpg");
        public OrbVisual AugOrb = new OrbVisual("Aug", @"Orbs\AugOrb.jpg");

        public OrbVisual AltOrbSmall = new OrbVisual("Alt", @"Orbs\AltSmall.jpg");
        public OrbVisual AugOrbSmall = new OrbVisual("Aug", @"Orbs\AugSmall.jpg");

        private CraftHelper CraftingCraftHelper = new CraftHelper(true);
        private InventorySet orbsBringer = new InventorySet();

        StashHandler stashHandler = new StashHandler();
        public CraftingItem(string itemName, string pathToImage)
        {
            Item = new OrbVisual(itemName, pathToImage);
        }
        public bool CraftGoodMod()
        {
            bool isItemGotGGMods = false;
            bool isAllNeededFound = orbsBringer.GetOrbsAndItemToInventory(stashHandler ,Item, AltOrb, AugOrb);
            while (isAllNeededFound && isItemGotGGMods == false)
            {
                isItemGotGGMods = DoCrafting();
                if (isItemGotGGMods == true)
                {
                    Console.WriteLine("Crafted!");
                    //Thread.Sleep(3000);
                    orbsBringer.PutCraftedItemInTabAndReturnOrbsLocation(stashHandler ,Item, AltOrb, AugOrb);
                    return true;
                }
                this.CraftingCraftHelper.isCheckLocationNeeded = true;
                isAllNeededFound = orbsBringer.GetOrbsFromStash(stashHandler ,AltOrb, AugOrb, true);
            }
            return isItemGotGGMods;
        }
        public static void TestImage()
        {
            //for (int i = 0; i < 4; i++)
            //{
            //    var Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //    orbsBringer.GetOrbFromStash(Item, Screen);
            //    Thread.Sleep(200);
            //}
        }
        private bool DoCrafting()
        {
            int counttries = 0;
            while (counttries < 20)
            {
                CraftingCraftHelper.CraftItemAltAugMethode(Item, AltOrb, AugOrb);

                POEMods.ItemMods craftedItem = CraftingCraftHelper.GetItemFromCopy();
                if (craftedItem.Mods.Count <= 1)
                {
                    Thread.Sleep(500);
                    craftedItem = CraftingCraftHelper.GetItemFromCopyWaitRetry();
                }
                Console.WriteLine(counttries + ": \n" + craftedItem.Mods[0].FullMod + "\n" + craftedItem.Mods[1].FullMod + "\n");
                if (CraftingCraftHelper.CheckIfItemHaveGoodMods(craftedItem))
                {
                    Thread.Sleep(2000);
                    return true;
                }
                counttries++;            
            }
            return false;
        }

        private class InventorySet
        {
            Color[,] Screen;
            public OrbVisual Stash = new OrbVisual("Stash", @"IsStashOpenVerification.jpg");
            public bool GetOrbsAndItemToInventory(StashHandler stashHandler ,OrbVisual item, OrbVisual Alt, OrbVisual Aug)
            {
                if (GetOrbsFromStash(stashHandler ,Alt, Aug, false))
                {
                    OpenTab(stashHandler ,"ItemsToCraftTab");
                    return GetOrbFromLocation(item, Logistic.Enums.ScreenTypes.stash);
                }
                return false;
            }

            public bool GetOrbsFromStash(StashHandler stashHandler ,OrbVisual Alt, OrbVisual Aug, bool isReturnOrbFirst)
            {
                OpenTab(stashHandler ,"CurrencyTab");
                Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                if (isReturnOrbFirst)
                    MoveItemToInventoryOrStash(Alt, Aug);
                bool isAltFound = GetOrbFromLocation(Alt, Logistic.Enums.ScreenTypes.stash);
                bool isAugFound = GetOrbFromLocation(Aug, Logistic.Enums.ScreenTypes.stash);
                if (isAltFound && isAugFound != true)
                    Console.WriteLine("isAltFound or isAugFound was not found");
                return isAltFound && isAugFound;
            }
            public bool PutCraftedItemInTabAndReturnOrbsLocation(StashHandler stashHandler ,OrbVisual item, OrbVisual Alt, OrbVisual Aug)
            {
                OpenTab(stashHandler ,"CraftedItemsTab");
                Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(item.LocationPoint);
                OpenTab(stashHandler ,"CurrencyTab");
                Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                GetOrbFromLocation(Alt, Logistic.Enums.ScreenTypes.inventory);
                GetOrbFromLocation(Aug, Logistic.Enums.ScreenTypes.inventory);
                return true;
            }
            private bool GetOrbFromLocation(OrbVisual Orb, Logistic.Enums.ScreenTypes searchLocationTypein)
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
            private Point GetPossition(Color[,] globalScreen, Color[,] itemMatrix, Logistic.Enums.ScreenTypes searchLocationTypein)
            {
                if (searchLocationTypein == Logistic.Enums.ScreenTypes.stash)
                    return ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(globalScreen, itemMatrix, 0.9, 100, 770, 0, 600);
                else if (searchLocationTypein == Logistic.Enums.ScreenTypes.inventory)
                    return ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(globalScreen, itemMatrix, 0.9, 550, 820, 1070, 1680);
                return new Point(-1, -1);
            }

            private void OpenTab(StashHandler stashHandler,string stashName)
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

            private bool VerifyStashOpen()
            {
                return ImageAnalyzer.CheckIfPointSuccessfull(Stash.LocationPoint);
            }
        }
        private class CraftHelper
        {
            public void CraftItemAltAugMethode(OrbVisual Item, OrbVisual AltOrb, OrbVisual AugOrb)
            {
                if (GetItemAndOrbsLocations(Item, AltOrb, AugOrb))
                {
                    UseOrbOnItem(Item, AltOrb);
                    UseOrbOnItem(Item, AugOrb);
                }
                Thread.Sleep(100);
            }
            private bool GetItemAndOrbsLocations(OrbVisual Item, OrbVisual AltOrb, OrbVisual AugOrb)
            {
                if (isCheckLocationNeeded)
                {
                    Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    Item.LocationPoint = GetPossition(Screen, Item.ItemMatrix);
                    AltOrb.LocationPoint = GetPossition(Screen, AltOrb.ItemMatrix);
                    AugOrb.LocationPoint = GetPossition(Screen, AugOrb.ItemMatrix);
                    isCheckLocationNeeded = false;
                    bool isAllLocationsFound = ImageAnalyzer.CheckIfPointSuccessfull(AltOrb.LocationPoint) && ImageAnalyzer.CheckIfPointSuccessfull(Item.LocationPoint) && ImageAnalyzer.CheckIfPointSuccessfull(AugOrb.LocationPoint);
                    //if (isAllLocationsFound == false)
                    //    Console.WriteLine();

                    return isAllLocationsFound;
                }
                return true;
            }
            public bool CheckIfItemHaveGoodMods(POEMods.ItemMods Item)
            {
                if (Item.IsHaveGoodMinionDamageIncrease() && Item.IsHaveLife())
                    return true;
                if (Item.IsHaveGoodMinionDamageAdd() && Item.IsHaveLife())
                    return true;
                if (Item.IsHaveGoodMinionDamageAdd() && Item.IsHaveGoodMinionDamageIncrease())
                    return true;

                int GGModsWanted = 2;
                if (Item.IsHaveIncreasedLife() || Item.IsHaveEnergyShield() || Item.IsHaveEnergyAreaDamageMode())
                    GGModsWanted = 1;

                if (Item.IsHaveCritMultiplier(GGModsWanted * 10) || Item.IsHaveSpellCritMultiplier(GGModsWanted * 10))
                    return true;
                if (Item.IsHaveMoreThanOneSpellMod(GGModsWanted))
                    return true;
                if (Item.IsHaveMoreThanOneCastSpeedMod(GGModsWanted))
                    return true;
                if (Item.IsHaveMoreThanOneAttackSpeedMod(GGModsWanted))
                    return true;

                if (Item.IsHaveMoreThanOneElementalAndSpelDamageMod(GGModsWanted))
                    return true;
                if (Item.IsHaveMoreThanOneCritMulAndSpellDamageMod(GGModsWanted))
                    return true;
                if (Item.IsHaveMoreThanOneCritMulAndElementalDamageMod(GGModsWanted))
                    return true;

                return false;
            }
            public bool isCheckLocationNeeded;
            public CraftHelper(bool isNeed)
            {
                isCheckLocationNeeded = isNeed;
            }
            private Point GetPossition(Color[,] Screen, Color[,] Img)
            {
                return ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, Img, 0.9, 540, 1080, 1040, 1920);
            }
            private void UseOrbOnItem(OrbVisual Item, OrbVisual Orb)
            {
                MouseActions.RightClickOnPoint(Orb.LocationPoint);
                Thread.Sleep(50);
                MouseActions.ClickOnPoint(Item.LocationPoint);
                Thread.Sleep(50);
            }
            public POEMods.ItemMods GetItemFromCopy()
            {
                POEMods.Data.MakeaCopy();
                POEMods.ItemMods Item = POEMods.Data.GetDataOfCopiedItem(POEMods.Data.GetTextFromClipBoard());
                return Item;
            }
            public POEMods.ItemMods GetItemFromCopyWaitRetry()
            {
                POEMods.ItemMods craftedItem = GetItemFromCopy();
                if (craftedItem.Mods.Count <= 1)
                {
                    Thread.Sleep(500);
                    return GetItemFromCopy();
                }
                return craftedItem;
            }
        }

    }

    public class CraftingItems
    {
        private CraftingItem _ghastlyEyeJewel = new CraftingItem("GhastlyEyeJewel", @"CraftingItems\GhastlyEyeJewel.jpg");
        private CraftingItem _cobaltJewel = new CraftingItem("GhastlyEyeJewel", @"CraftingItems\CobaltJewel.jpg");
        public CraftingItem GhastlyEyeJewel { get { return _ghastlyEyeJewel; } set { _ghastlyEyeJewel = value; } }
        public CraftingItem CobaltJewel { get { return _cobaltJewel; } set { _cobaltJewel = value; } }
    }

    //public interface iItemVisual
    //{
    //    string Name { get; set; }
    //    Color[,] ItemMatrix { get; set; }
    //    Point LocationPoint { get; set; }
    //}
    //public class OrbVisual : iItemVisual
    //{
    //    public Color[,] ItemMatrix { get; set; }
    //    public string Name { get; set; }
    //    public Point LocationPoint { get; set; }
    //    public void MoveItemToInventoryOrStash()
    //    {
    //        Logistic.Handlers.ItemHandle.GetItemusingCtrlKey(LocationPoint);
    //    }
    //    public void RefreshLocationPoint(Color[,] Screen, double Similarity)
    //    {
    //        Point LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix, Similarity);
    //    }
    //    public void RefreshLocationPoint(Color[,] Screen, double Similarity, int HStart, int HEnd, int WStart, int WEnd)
    //    {
    //        Point LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix, 0.9, HStart, HEnd, WStart, WEnd);
    //    }
    //    public void RefreshLocationPoint(Color[,] Screen)
    //    {
    //        Point LocationPoint = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(Screen, this.ItemMatrix);
    //    }
    //    public OrbVisual(string name, string PathToImg)
    //    {
    //        Name = name;
    //        ItemMatrix = ImageAnalyzer.GetImage(PathToImg);
    //    }
    //}

    //public class CraftItemVisual : iItemVisual
    //{
    //    public Color[,] ItemMatrix { get; set; }
    //    public string Name { get; set; }
    //    public Point LocationPoint { get; set; }
    //    public CraftItemVisual(string name, string PathToImg)
    //    {
    //        Name = name;
    //        ItemMatrix = ImageAnalyzer.GetImage(PathToImg);
    //    }
    //}
}
