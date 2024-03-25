using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas;
using POENotifications;
using System;
using System.Collections.Generic;
using System.Threading;
using static Logistic.Handlers;

namespace POEAutomation.SideWorkAI
{
    public class ChaosHandler
    {
        StashHandler stashHandler;
        HighGate HighGate;
        IImageConfigurationResolution ImageConfigurationResolution;

        public void SellChaosSets(BasicAiActions basicAi, IImageConfigurationResolution imageConfigurationResolution, ClientHandler clientHandler)
        {
            SellChaosSets(15);

            stashHandler = new StashHandler();
            HighGate = new HighGate(basicAi, imageConfigurationResolution, clientHandler);

            ImageConfigurationResolution = imageConfigurationResolution;
        }

        public void SellChaosSets(int AmountOfSets)
        {
            Console.WriteLine("Chaos Recepie Started");
            for (int i = 0; i < AmountOfSets; i++)
            {
                if (Program.IsProgWorking == true)
                {
                    StashHandle.GetItemsFromChaosRecepieFromStushPage(stashHandler);
                    StashHandle.ExitStash();
                    HighGate.HighGateSelectSellAtVendor();
                    List<Item> ItemsInInventory = Inventory.GetCurrentItemsList();
                    Inventory.SellItems(ItemsInInventory);
                    Thread.Sleep(100);
                    Program.PlayMediaSound();

                    bool Isok = StashHandle.OpenStash(ImageConfigurationResolution.StashImg, ImageConfigurationResolution.StashVerification);
                    Console.WriteLine("Go to Stash... Status " + Isok);

                    Program.PlayMediaSound();
                    Thread.Sleep(1000);
                }
                else
                    Thread.Sleep(3000);
            }
            System.Windows.Forms.SendKeys.SendWait("{ESC}");
            Console.WriteLine("Chaos Recepie Done");
        }
    }
}
