using ImageProcessing.ImagesConfig.Abstactrion;
using Logistic;
using ManaFistBooster;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.Abstraction;
using POEAutomation.Areas.TownAreas;
using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace POEAutomation.Areas
{
    public class BloodEqueduc : AreaBase, IArea
    {
        public int TimeAddon = 0;

        private MakeActions MakeActions;

        private HighGate HighGate;
        private Sarn Sarn;

        public BloodEqueduc(IImageConfigurationResolution ImageConfiguration, Build charBuild, BasicAiActions basicAi, HideOut hideOut, MakeActions makeActions, HighGate highGate, Sarn sarn, PoeProccessHandler poeProccess) : base(charBuild, basicAi, hideOut, ImageConfiguration, poeProccess)
        {
            MakeActions = makeActions;
            HighGate = highGate;
            Sarn = sarn;
        }

        public bool GoGoGo(StashHandler stashHandler, Color[,] SkillIconInTown)
        {
            SendKeys.SendWait("w");

            int Direction = 1;
            int Counter = 0;
            Program.IsReachedTown = false;
            bool IsStartedNewRound = false;

            var StartTime = DateTime.Now;
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |BloodEquaducGoGoGo Started\n______________________________" + Environment.NewLine);

            MakeActions.DoStartActions(Program.UsedBuild.Build);
            TimeAddon = 0;

            Program.NumberPicksInARow = 0;
            Color[,] PrevScreenImage = Program.NewScreenImage;
            BasicAi.LevelUpGems();

            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Leveling Gems Done" + Environment.NewLine);

            while (VerifyNotReachedTownYet(SkillIconInTown) || Program.IsTooManyPicks == true)
            {
                if (Program.IsProgWorking == true && Program.IsTooManyPicks == false)
                {
                    Program.NumberPicksInARow = 0;
                    Program.NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

                    Program.IsTownFoundSuccessfully = HighGate.EnterTownIfReachedGate(Program.NewScreenImage, 0.95, 490, 590, 580, 680);
                    if (!Program.IsTownFoundSuccessfully && !Program.IsSomethingFound)
                    {
                        Program.NumberPicksInARow = 0;
                        MakeaDesitionWhereToMoveAndGo(ref Direction, ref Counter, ref IsStartedNewRound, Program.IsReachedTown, Program.NewScreenImage, PrevScreenImage);
                    }

                    DrinkFlasksIfNeeded(Program.NewScreenImage);

                    PrevScreenImage = Program.NewScreenImage;

                }
                else if (Program.IsTooManyPicks == true)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Inventory Full going to Sarn" + Environment.NewLine);
                    bool IsAllGood = GoEmptyStashAndBack(stashHandler);
                    //Program.player.Play();
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Came Back from Sarn| IsAllGood=" + IsAllGood + Environment.NewLine);
                    Movement.ReversLastStep();
                    Program.IsTooManyPicks = false;
                    Program.IsPickItemBlocked = false;
                    Thread.Sleep(3000);
                    SendKeys.SendWait("w");
                }
                else
                    Thread.Sleep(700);

                if ((DateTime.Now - StartTime).TotalMinutes > 20)
                {
                    bool IWsBtn = BasicAi.CheckIfDestroyBtnAppearedAndClickOnIt();
                    if (IWsBtn == true)
                    {
                        StartTime = DateTime.Now;
                    }
                    else
                    {
                        File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |20min cant find town" + Environment.NewLine);
                        return false;
                        //Console.ReadKey();
                    }
                }
            }

            string Seconds = Program.GetStringSecondsDisplay((DateTime.Now - StartTime).Seconds);
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + "| Reached Town, Took " + (DateTime.Now - StartTime).Minutes + " : " + Seconds + Environment.NewLine);
            Program.WriteLoopTimeMessage(StartTime, "| Reached Town, Took ");
            return true;
        }

        public bool CheckIfInOrOutOfTown()
        {
            return BasicAi.CheckIfInOrOutOfTown();
        }

        public bool WaitUntilOutOfTown()
        {
            return BasicAi.WaitUntilOutOfTown();
        }

        public bool ReachWPInTownFromAnywhereAndStartNEwInstance()
        {
            return HighGate.ReachWPInTownFromAnywhereAndStartNEwInstance();
        }

        public bool OpenNewInstance()
        {
            return HighGate.OpenBloodEqueducNewInstance();
        }

        public bool GoEmptyStashAndBack(StashHandler stashHandler)
        {
            bool IsAllGood = BasicAi.OpenPortal();

            Thread.Sleep(1000);
            BasicAi.EnterPortal();
            Thread.Sleep(7000);

            GoToHideOutStoreAndSellItems(stashHandler);

            HideOut.GoToDelve();
            HideOut.ClickOnWayPoint();

            HideOut.OnWorldMapPressOnPart2();
            HideOut.OnWorldMapPressOnAct8();
            HideOut.OnWorldMapClickOnSarn();
            Thread.Sleep(5000);

            bool IsAllOK = HideOut.AreaOpenedSucessfully("You have entered The Sarn");
            if (IsAllOK)
                IsAllOK = Sarn.EnterPortalInSarn();

            return IsAllOK;
        }

        private void MakeaDesitionWhereToMoveAndGo(ref int Direction, ref int Counter, ref bool IsStartedNewRound, bool IsReachedTown, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        {
            if (!IsReachedTown && !Program.IsSomethingFound)
            {
                try
                {
                    Program.NumberPicksInARow = 0;
                    MoveToTheDirectionsAndCheckifReachedTown(NewScreenImage, Direction);
                    Program.IsReachedTown = ImageConfiguration.LoadingScreenLocation.CheckIfImageAppear(NewScreenImage);
                    if (Program.IsReachedTown == false && Program.IsSomethingFound == false)
                        CheckifStuckAndChangeDirection(ref Direction, ref Counter, ref IsStartedNewRound, NewScreenImage, PrevScreenImage);
                    Thread.Sleep(330);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            else
            {
                Thread.Sleep(250);
            }
        }

        private void MoveToTheDirectionsAndCheckifReachedTown(Color[,] NewScreenImage, int Direction)
        {
            if (Direction == 1)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorthWest();

            }
            if (Direction == 2)
            {
                if (CheckIfGrayOntheWest(NewScreenImage) == false)
                    Movement.StepWest();

            }
            if (Direction == 3)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorthWest();

            }
            if (Direction == 4)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorth();

            }
            if (Direction == 5)
                if (CheckIfGrayOntheEast(NewScreenImage) == false)
                    Movement.StepNorthEast();

            Thread.Sleep(300 + TimeAddon);
        }

        private static void CheckifStuckAndChangeDirection(ref int Direction, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        {
            int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(NewScreenImage, PrevScreenImage);
            if (Changes < 300 && Direction == 1 && Counter > 1)
            {//direction =1 -> NW
                Counter = 0;
                if (CheckIfGrayOntheWest(NewScreenImage) == false)
                {
                    Movement.StepSouth();
                    Thread.Sleep(100);
                    Direction = 2;
                }
                else if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                {
                    Direction = 3;
                }
                else
                    Direction = 4;

            }
            else if (Changes < 300 && Direction == 2 && Counter > 1)
            {//direction = 2 -> W
                Counter = 0;
                Direction = 3;
            }
            else if (Changes < 300 && Direction == 3 && Counter > 1)
            {//direction = 3 -> NW
                Counter = 0;
                Direction = 4;
            }
            else if (Changes < 300 && Direction == 4 && Counter > 1)
            {//direction = 4 -> N
                Counter = 0;
                if (CheckIfGrayOntheEast(NewScreenImage) == false)
                    Direction = 5;
                else
                    Direction = 1;
            }
            else if (Changes < 300 && Direction == 5 && Counter > 1)
            {//direction = 5 -> NE

                Movement.GoSouthEast(2);
                Movement.GoNorthEast(4);
                Movement.GoNorthWest(2);

                SendKeys.SendWait("w");
                Direction = 1;
            }

            else if (Changes < 300)
                Counter++;
        }

        private static bool CheckIfGrayOntheNorth(Color[,] Screen)
        {
            int counter = 0;
            for (int j = 200; j < 300; j++)
            {
                if (ImageAnalyzer.CheckIfPixelIsGray(Screen[150, j]))
                    counter++;
            }
            if (counter >= 80)
                return true;
            return false;
        }

        private static bool CheckIfGrayOntheEast(Color[,] Screen)
        {
            int counter = 0;
            for (int j = 1000; j < 1100; j++)
            {
                if (ImageAnalyzer.CheckIfPixelIsGray(Screen[150, j]))
                    counter++;
            }
            if (counter >= 80)
                return true;
            return false;
        }

        private static bool CheckIfGrayOntheWest(Color[,] Screen)
        {
            int counter = 0;
            for (int j = 20; j < 120; j++)
            {
                if (ImageAnalyzer.CheckIfPixelIsGray(Screen[750, j]))
                    counter++;
            }
            if (counter >= 80)
                return true;
            return false;
        }
    }
}
