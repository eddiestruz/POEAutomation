using ImageProcessing;
using MouseAndKeyBoardActions;
using ORBS;
using System.Drawing;
using System.Threading;

namespace AutoCrafting
{
    public class CraftActions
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

                //Item.LocationPoint = GetPossition(Screen, Item.ItemMatrix);
                //Item should be set near the scrolls at row - 0 col - 1)
                Item.LocationPoint = new Point(605,1385); //For window1920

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

            if (Item.IsHaveIncreasedPhysicalDamage(1))
                return true;
            if (Item.IsHaveAddPhysicalDamage(1))
                return true;
            if (Item.IsHaveIncreasedPhysicalAndAccuracy(1))
                return true;

            return false;
        }

        public bool isCheckLocationNeeded;

        public CraftActions(bool isNeed)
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
