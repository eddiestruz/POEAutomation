using System;
using System.Threading;
using Logistic;
using AutoCrafting;
using ImageProcessing.ImagesConfig;
using ImageProcessing.ImagesConfig.Abstactrion;

namespace ORBS
{
    public class CraftingItem
    {
        IImageConfigurationResolution m_Config;

        public OrbVisual Item;
        public OrbVisual AltOrb;
        public OrbVisual AugOrb;

        public OrbVisual AltOrbSmall;
        public OrbVisual AugOrbSmall;

        private CraftActions CraftingCraftHelper = new CraftActions(true);
        private InventorySet orbsBringer;

        StashHandler stashHandler = new StashHandler();

        public CraftingItem(string itemName, string pathToImage, string resolutionName)
        {
            m_Config = ConfigurationResolutionFactory.GetInstance(resolutionName);

            AltOrb = new OrbVisual("Alt", $@"Orbs\{m_Config.Path}\AltOrb.jpg");
            AugOrb = new OrbVisual("Aug", $@"Orbs\{m_Config.Path}\AugOrb.jpg");

            AltOrbSmall = new OrbVisual("Alt", $@"Orbs\{m_Config.Path}\AltSmall.jpg");
            AugOrbSmall = new OrbVisual("Aug", $@"Orbs\{m_Config.Path}\AugSmall.jpg");

            Item = new OrbVisual(itemName, pathToImage);

            orbsBringer = new InventorySet($@"Orbs\{m_Config.Path}");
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
                    //Thread.Sleep(2000);
                    return true;
                }
                counttries++;            
            }

            return false;
        }
    }
}
