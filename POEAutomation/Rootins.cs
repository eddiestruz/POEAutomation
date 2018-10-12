using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation
{
    class Rootins
    {
        public static void BloodEquaducGoGoGo(Color[,] RFSkillIconInTown, Color[,] GemLevelUpPlusIcon)
        {
            int Direction = 1;
            int Counter = 0;
            Program.IsReachedTown = false;
            bool IsStartedNewRound = false;

            var StartTime = DateTime.Now;
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |BloodEquaducGoGoGo Started\n______________________________" + Environment.NewLine);
            //Start RF
            System.Windows.Forms.SendKeys.SendWait("w");
            AI.TimeAddon = 0;
            Program.NumberPicksInARow = 0;
            Color[,] PrevScreenImage = Program.NewScreenImage;

            AI.LevelUpGems(GemLevelUpPlusIcon);
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Leveling Gems Done" + Environment.NewLine);
            while (Program.IsReachedTown == false && (AI.CheckIfInTown(RFSkillIconInTown) == false || Program.IsTooManyPicks == true))
            {
                AI.DrinkFlasksIfNeeded(Program.NewScreenImage);
                if (Program.IsProgWorking == true && Program.IsTooManyPicks == false)
                {
                    Program.NumberPicksInARow = 0;
                    Program.NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    Program.IsReachedTown = AI.EnterTownIfReachedGate(Program.NewScreenImage, 0.95, 490, 590, 580, 680);
                    if (Program.IsReachedTown == false && Program.IsSomethingFound == false)
                    {
                        Program.NumberPicksInARow = 0;
                        AI.MakeaDesitionWhereToMoveAndGo(ref Direction, ref Counter, ref IsStartedNewRound, Program.IsReachedTown, Program.NewScreenImage, PrevScreenImage);
                    }

                    PrevScreenImage = Program.NewScreenImage;

                }
                else if (Program.IsTooManyPicks == true)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Inventory Full going to Sarn" + Environment.NewLine);
                    bool IsAllGood = AI.GoToSarnEmptyStashAndBack(Program.StashImg, Program.StashVerification);
                    Program.player.Play();
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Came Back from Sarn| IsAllGood=" + IsAllGood + Environment.NewLine);
                    Program.IsTooManyPicks = false;
                    Program.IsPickItemBlocked = false;
                    Thread.Sleep(3000);
                    System.Windows.Forms.SendKeys.SendWait("w");
                }
                else
                    Thread.Sleep(700);
                if (AI.CheckIfInTown(Program.RFSkillIconInTown) == true)
                {
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |appeared in Town Somehow, Activate 'ReachWPInTownFromAnywhere'" + Environment.NewLine);
                    AI.CheckIfDestroyBtnAppearedAndClickOnIt();
                    bool IsNewInstanceStarted = false;
                    bool IsInSarn = AI.CheckifInSarnTown();
                    if (IsInSarn == true)
                        IsNewInstanceStarted = AI.ReachWPInSarnFromAnywhereAndStartNEwInstance();
                    else//not in Sarn
                        IsNewInstanceStarted = AI.ReachWPInTownFromAnywhereAndStartNEwInstance();
                    if (IsNewInstanceStarted == true)
                        File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |ReachWPInTownFromAnywhere was successfully done" + Environment.NewLine);
                    else
                        File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Can't find Town ReachWPInTownFromAnywhere failed" + Environment.NewLine);
                    Program.IsResqueWasUsed = true;
                    StartTime = DateTime.Now; 
                }
                if ((DateTime.Now - StartTime).TotalMinutes > 20)
                {
                    Program.IsProgWorking = false;
                    File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |20min cant find town, Prog Stuck" + Environment.NewLine);
                    Console.ReadKey();
                }
            }
            string Seconds = Program.GetStringSecondsDisplay((DateTime.Now - StartTime).Seconds);
            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + "| Reached Town, Took " + (DateTime.Now - StartTime).Minutes + " : " + Seconds + Environment.NewLine);
            Program.WriteLoopTimeMessage(StartTime, "| Reached Town, Took ");

        }
        public static void StartBloodEquaducNewInstance(Color[,] RFSkillIconInTown, Color[,] StashImg, Color[,] StashVerification)
        {
            Program.IsReachedTown = false;
            Program.IsTooManyPicks = false;
            Program.NumberPicksInARow = 0;

            if (Program.IsProgWorking == true)
            {
                if (Program.IsResqueWasUsed == false)
                {
                    if (AI.WaitUntilInTown(RFSkillIconInTown))
                    {
                        if (AI.CheckifInSarnTown() == true)
                            AI.ReachWPInSarnFromAnywhereAndStartNEwInstance();
                        else
                        {
                            AI.HighGateClickOnStush();

                            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Stash Actions Started" + Environment.NewLine);
                            bool IsAllOk = AI.HighGateDoStashActions();
                            bool IsITemStack =  AI.CheckIfDestroyBtnAppearedAndClickOnIt();
                            File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Stash Actions Done | IsAllOk=" + IsAllOk + Environment.NewLine);
                            Console.WriteLine(DateTime.Now + " | Done Set Items to Stash. Bool Result = " + IsAllOk);
                            if (IsAllOk == true || IsITemStack == false)
                            {
                                AI.HighGateFromVendorClickOnWayPoint();
                                Console.WriteLine(DateTime.Now + " | WP Was Clicked");
                            }
                            else
                            {
                                Program.IsResqueWasUsed = false;
                                IsAllOk = AI.ReachWPInTownFromAnywhere();
                            }
                        }
                    }
                }
                else
                    Program.IsResqueWasUsed = false;
                Console.WriteLine(DateTime.Now + " | Starting New Instance");
                bool IsInstanceOk = AI.OpenBloodEqueducNewInstance();

                int tries = 0;
                while (AI.CheckIfInTown(RFSkillIconInTown) && tries < 20)
                {
                    AI.ReachWPInTownFromAnywhereAndStartNEwInstance();
                    tries++;
                }
                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |New Instance Started | Result=" + IsInstanceOk + Environment.NewLine);
            }

            //wait until new instance open
            Thread.Sleep(5000);
            Program.player.Play();
        }
        public static void BeachMapGoGoGo(Color[,] GemLevelUpPlusIcon)
        {
            bool IsMapDone = false;
            int Direction = 0;
            int Counter = 0;
            Program.IsReachedTown = false;
            bool IsStartedNewRound = false;

            var StartTime = DateTime.Now;
            //Start RF
            System.Windows.Forms.SendKeys.SendWait("w");
            AI.TimeAddon = 0;
            Program.NumberPicksInARow = 0;
            Color[,] PrevScreenImage = Program.NewScreenImage;
            int DirectionSteps = 0;

            AI.LevelUpGems(GemLevelUpPlusIcon);

            Movement.ResetLocation();

            List<DateTime> DirectionsChangedTimeHistory = new List<DateTime>();
            while (IsMapDone == false)
            {
                if (Program.IsProgWorking == true)
                {
                    Program.NumberPicksInARow = 0;
                    Program.NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(Program.NewScreenImage, PrevScreenImage);
                    if (Program.IsSomethingFound == false)
                    {
                        Program.NumberPicksInARow = 0;
                        AI.BeachMapWhereToMoveAndGo(ref Direction, ref DirectionSteps, ref Counter, ref IsStartedNewRound, Program.NewScreenImage, PrevScreenImage, Changes, DirectionsChangedTimeHistory);
                    }
                    AI.DrinkFlasksIfNeeded(Program.NewScreenImage);
                    PrevScreenImage = Program.NewScreenImage;
                }
                else
                    Thread.Sleep(700);
                if ((DateTime.Now - StartTime).TotalMinutes > 6)
                {
                    Program.ShowGraph = true;
                    Console.WriteLine(DateTime.Now + " | Stuck recovery need");
                    Console.ReadKey();
                }
            }
            Program.WriteLoopTimeMessage(StartTime, "| Reached Town, Took ");
        }
        public static void StartNewMap(Color[,] StashVerification, Color[,] BitchMapItemImg, Color[,] StashDropDownImage, Color[,] MapDeviceImg, Color[,] InMapDeviceActivateBtnImg, Color[,] BitchNameImg)
        {
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool IsStashFound = AI.HideOutClickOnStash(Program.StashImg, StashVerification);
            Thread.Sleep(1000);
            AI.GetMapToInventory(BitchMapItemImg, StashDropDownImage);
            Thread.Sleep(100);
            NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapDeviceLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage, MapDeviceImg, 0.9);
            if (MapDeviceLocation.X != -1 && MapDeviceLocation.Y != -1)
                MouseActions.ClickOnPoint(MapDeviceLocation);
            else
                throw new Exception("Map Device wasnt found");
            Thread.Sleep(2000);
            AI.GetMapFromInventory(BitchMapItemImg, StashDropDownImage);
            AI.ClickActivateMapDevice(InMapDeviceActivateBtnImg);
            Thread.Sleep(5000);
            AI.EnterMap(BitchNameImg);
        }
    }
}


