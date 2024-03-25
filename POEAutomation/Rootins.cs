using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using LogProject;
using POEAutomation.Areas.Abstraction;
using POEAutomation.Areas.TownAreas;
using System;
using System.IO;

namespace POEAutomation
{
    class Rootins
    {
        public IImageConfigurationResolution ImageConfigurationResolution;
        public StashHandler stashHandler;

        public Sarn Sarn;
        public HighGate HighGate;
        public IArea Area;

        ILogger Logger;

        public Rootins(IArea area, HighGate highGate, Sarn sarn, IImageConfigurationResolution imageConfigurationResolution, ILogger logger)
        {
            this.Area = area;
            this.ImageConfigurationResolution = imageConfigurationResolution;
            this.stashHandler = new StashHandler();
            this.HighGate = highGate;
            this.Sarn = sarn;

            Logger = logger;
        }

        public bool StartAreaRun(bool IsAllGood)
        {
            if (IsAllGood)
                IsAllGood = Area.GoGoGo(stashHandler, ImageConfigurationResolution.RFInTownIcon);
            if (IsAllGood)
                IsAllGood = HandleLootAndStartBloodEquaducNewInstance(stashHandler);

            if (!IsAllGood)
            {
                IsAllGood = Area.ReStartGameLoginAndStartNewInstanceUntilWorks();
                if (IsAllGood)
                    IsAllGood = Area.OpenNewInstance();
            }

            return IsAllGood;
        }

        public bool HandleLootAndStartBloodEquaducNewInstance(StashHandler stashHandler)
        {
            Program.IsReachedTown = false;
            Program.IsTownFoundSuccessfully = false;
            Program.IsTooManyPicks = false;
            Program.NumberPicksInARow = 0;
            bool areaOpened = true;

            if (Program.IsProgWorking == true)
            {
                Area.GoToHideOutStoreAndSellItems(stashHandler);


                bool IsInstanceOk = Area.OpenNewInstance();
                if (!IsInstanceOk)
                {
                    Logger.Error(" Area.OpenNewInstance() returned false");
                    return false;
                }

                //int tries = 0;
                //areaOpened = Area.ReachWPInTownFromAnywhereAndStartNEwInstance();
                //    tries++;

                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |New Instance Started | Result=" + IsInstanceOk + Environment.NewLine);
            }

            //Area.WaitUntilOutOfTown(); //wait until new instance open

            return areaOpened;
        }
    }
}


