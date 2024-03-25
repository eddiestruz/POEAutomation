using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using POEAutomation.AIImplementation;
using POENotifications;
using System;
using System.Collections.Generic;
using System.Threading;

namespace POEAutomation.Areas.TownAreas.Abstraction
{
    public abstract class TownAreaBase : WayPointWorldMenu
    {
        public BasicAiActions BasicAi;
        public ClientHandler clientHandler;

        public TownAreaBase(BasicAiActions basicAi, IImageConfigurationResolution imageConfiguration, ClientHandler clientHandler) : base(imageConfiguration)
        {
            BasicAi = basicAi;
            this.clientHandler = clientHandler; 
        }

        public bool OpenStash()
        {
            bool isFound = ImageConfiguration.Stash.ClickOnImage();
            if (!isFound)
                isFound = ImageConfiguration.Stash.ClickOnImageFullscreen();

            if (!isFound)
                return false;

            Thread.Sleep(5000);
            return true;
        }

        public bool VerifyStashOpen()
        {
            return ImageConfiguration.StashVerificationLocation.CheckIfImageAppear(0);
        }

        public bool StoreAndSellItems(StashHandler stashHandler)
        {
            List<Handlers.Item> ItemList = Handlers.Inventory.EmptyInventoryItemsToStushes(stashHandler, ImageConfiguration.StashVerification);
            Handlers.Inventory.IdentifyItems(ItemList);
            bool IsOK = Handlers.Inventory.VerifyStashStillOpen(ImageConfiguration.StashVerification);
            if (IsOK)
            {
                ExitStash();

                IsOK = SellItemsToVendor(ItemList);
                Thread.Sleep(500);
            }

            return IsOK;
        }

        public void ExitStash()
        {
            StashHandle.ExitStash();
        }

        public bool SellItemsToVendor(List<Handlers.Item> ItemList)
        {
            bool IsOK = ClickOnVendor();
            if (!IsOK)
                return false;

            IsOK = BasicAi.VendorSelectSellItems();
            if (IsOK == true)
                Handlers.Inventory.SellItems(ItemList);

            var isAcceptBtnFound =  ImageConfiguration.AccepTradeWindowtBtn.ClickOnImage();
            if (!isAcceptBtnFound)
               return false;
            
            while (isAcceptBtnFound)
            {
                isAcceptBtnFound = ImageConfiguration.AccepTradeWindowtBtn.ClickOnImage();
                Thread.Sleep(500);
            }

            return true;
        }

        public bool AreaOpenedSucessfully(string notification)
        {
            var lines = clientHandler.GetLastEvent();
            foreach (var line in lines)
            {
                if (line.Contains(notification))
                {
                    var datetimeText = line.Split(' ');

                    DateTime eventTime = DateTime.ParseExact($"{datetimeText[0]} {datetimeText[1]}", "yyyy/MM/dd HH:mm:ss",
                                       System.Globalization.CultureInfo.InvariantCulture);

                    if (eventTime.AddSeconds(25) > DateTime.Now)
                        return true;
                }
            }

            return false;
        }

        public abstract bool ClickOnVendor();
    }
}
