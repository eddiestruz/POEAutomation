using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using ManaFistBooster;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.TownAreas;
using System;
using System.Drawing;

namespace POEAutomation.Areas.Abstraction
{
    public abstract class AreaBase
    {
        public Build Char;
        public IImageConfigurationResolution ImageConfiguration;
        public BasicAiActions BasicAi;
        public StashHandler stashHandler;
        public HideOut HideOut;
        public PoeProccessHandler PoeProccess;

        public AreaBase(Build charBuild, BasicAiActions basicAi, HideOut hideOut, IImageConfigurationResolution imageConfiguration, PoeProccessHandler poeProccess)
        {
            Char = charBuild;
            BasicAi = basicAi;
            ImageConfiguration = imageConfiguration;
            HideOut = hideOut;
            PoeProccess = poeProccess;

            this.stashHandler = new StashHandler();
        }

        protected bool VerifyNotReachedTownYet(Color[,] RFSkillIconInTown)
        {
            return Program.IsTownFoundSuccessfully == false && BasicAi.CheckIfInOrOutOfTown() == false;
        }

        public virtual bool GoToHideOutStoreAndSellItems(StashHandler stashHandler)
        {
            BasicAi.CheckIfDestroyBtnAppearedAndClickOnIt();

            HideOut.GoToHideOut();

            int count = 0;
            bool isallOk = false;
            while (!isallOk && count < 3)
            {
                if (HideOut.OpenStash())
                    if (HideOut.VerifyStashOpen())
                        isallOk = true;
                count++;
            }

            if (isallOk)
                isallOk = HideOut.StoreAndSellItems(stashHandler);
            else
                Console.WriteLine("stash not open");

            return isallOk;
        }

        public void DrinkFlasksIfNeeded(Color[,] NewScreenImage)
        {
            if (Program.IsProgWorking == true)
            {
                ManaFistBooster.Screen.screen.ScreenImage = NewScreenImage;

                Char.Flask.DrinkFlasksIfNeedTotal(Char.isCheckMana, Char.lifeBased, true);

                Char.SendNeededKeysFromThreads();
            }
        }

        public bool ReachWPInSarnFromAnywhereAndStartNEwInstance()
        {
            Console.WriteLine(DateTime.Now + " | ReachWPInSarnFromAnywhere Activated");
            Console.WriteLine(DateTime.Now + " | ReachWPInSarnFromAnywhere Was Done");
            return true;
        }

        public bool ReStartGameLoginAndStartNewInstanceUntilWorks()
        {
            return PoeProccess.ReStartGameLoginAndStartNewInstanceUntilWorks();
        }

    }
}
