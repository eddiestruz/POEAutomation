using ImageProcessing.ImagesConfig.Abstactrion;
using ManaFistBooster;
using POEAutomation.AIImplementation;
using POEAutomation.Areas.Abstraction;
using POEAutomation.Areas.TownAreas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POEAutomation.Areas
{
    public class BeachMap : MapBase
    {
        public BeachMap(Build charBuild, BasicAiActions basicAi, HideOut hideOut, IImageConfigurationResolution imageConfiguration, PoeProccessHandler poeProccessHandler) : base(charBuild, basicAi, hideOut, imageConfiguration, poeProccessHandler)
        { 
        }

        public bool ClickOnVendor()
        {
            throw new NotImplementedException();
        }

        //public static bool CheckifSeaExistOnTheWest(Color[,] NewScreenImage)
        //{
        //    int SeaCounter = 0;
        //    for (int i = 0; i <= 50; i += 8)
        //    {
        //        if (ImageAnalyzer.CheckIfPixelIsSea(NewScreenImage[750 + i, 8]))
        //            SeaCounter++;
        //    }

        //    if (SeaCounter >= 3)
        //        return true;

        //    return false;
        //}
        //public static bool CheckifSeaExistOnTheEast(Color[,] NewScreenImage)
        //{
        //    int SeaCounter = 0;
        //    for (int i = 0; i <= 500; i += 40)
        //    {
        //        if (ImageAnalyzer.CheckIfPixelIsSea(NewScreenImage[300 + i, 1480]))
        //            SeaCounter++;
        //    }

        //    if (SeaCounter >= 3)
        //        return true;

        //    return false;
        //}
        //public void CheckifStuckAndChangeDirectionMap(ref int Direction, ref int DirectionSteps, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        //{
        //    int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(NewScreenImage, PrevScreenImage);

        //    if (Changes < 300 && Direction == 0 && Counter > 1)
        //    {
        //        Counter = 0;
        //        Direction = 1;
        //    }
        //    if (Changes < 300 && Direction == 1 && Counter > 1)
        //    {
        //        Counter = 0;
        //        Direction = 2;
        //    }
        //    else if (Changes < 300 && Direction == 2 && Counter > 1)
        //    {
        //        Counter = 0;
        //        Direction = 3;
        //    }
        //    else if (Changes < 300 && Direction == 3 && Counter > 1)
        //    {
        //        Counter = 0;
        //        Direction = 4;
        //    }
        //    else if (Changes < 300 && Direction == 4 && Counter > 1)
        //    {
        //        Counter = 0;
        //        Direction = 5;
        //    }
        //    else if (Changes < 300 && Direction == 5 && Counter > 1)
        //    {
        //        Thread.Sleep(300);
        //        Movement.StepEast();
        //        Thread.Sleep(100);
        //        Counter = 0;

        //        Color[,] CheckWhereIAmNow = ImageAnalyzer.GetPartOfImage(NewScreenImage, 100, 471, 100, 276);
        //        double MatchPercent = ImageAnalyzer.FindImageInImageAtLocationMatchPercent(CheckWhereIam, CheckWhereIAmNow, 0, 0);
        //        if (MatchPercent >= 0.98)
        //        {
        //            TimeAddon += 250;
        //            Thread.Sleep(2000);
        //            Movement.StepNorthEast();
        //            Thread.Sleep(2000);
        //        }

        //        Direction = 1;

        //        CheckWhereIam = CheckWhereIAmNow;
        //    }

        //    else if (Changes < 300)
        //        Counter++;
        //}

        //public void BeachMapWhereToMoveAndGo(ref int Direction, ref int DirectionSteps, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage, int Changes, List<DateTime> DirectionsChangedTimeHistory)
        //{
        //    if (Program.IsSomethingFound == false)
        //    {
        //        Console.WriteLine("Direction =" + Direction + " Changes = " + Changes);
        //        try
        //        {
        //            Program.NumberPicksInARow = 0;
        //            if (Direction == 0)
        //            {
        //                Movement.StepWest();
        //                DirectionSteps++;
        //            }
        //            if (Direction == 0 && Changes < 100 && DirectionSteps >= 2 || CheckifSeaExistOnTheWest(NewScreenImage) == true)
        //            {
        //                Program.LocationBorders.Add(Program.CurrentLocation);
        //                Direction = 1;
        //                DirectionSteps = 0;
        //                DirectionsChangedTimeHistory.Add(DateTime.Now);
        //            }
        //            else if (Direction == 1)
        //            {
        //                //Console.WriteLine("East changes= " + Changes);
        //                if (DirectionSteps < 7)
        //                {
        //                    DirectionSteps++;
        //                    Movement.StepEast();
        //                    //if (AI.CheckifSandExistOnTheEast(NewScreenImage) == false || Changes < 300)
        //                    Program.IsSeatoTheEast = CheckifSeaExistOnTheEast(NewScreenImage);
        //                    if ((Program.IsSeatoTheEast || Changes < 100) && DirectionSteps > 1)
        //                    {
        //                        //Console.WriteLine("IsSeatoTheWest = " + IsSeatoTheEast);
        //                        Movement.StepWest();
        //                        Thread.Sleep(300);
        //                        Program.LocationBorders.Add(Program.CurrentLocation);
        //                        DirectionSteps = 0;
        //                        Direction = 2;
        //                        DirectionsChangedTimeHistory.Add(DateTime.Now);
        //                    }
        //                }
        //                else
        //                {
        //                    DirectionSteps = 0;
        //                    Direction = 2;
        //                    DirectionsChangedTimeHistory.Add(DateTime.Now);
        //                }
        //            }
        //            else if (Direction == 2)
        //            {
        //                if (DirectionSteps < 7)
        //                {
        //                    //Console.WriteLine("west changes= " + Changes );
        //                    DirectionSteps++;
        //                    Movement.StepNorthWest();
        //                    //if (AI.CheckifSandExistOnTheWest(NewScreenImage) == false || Changes < 300)

        //                    if ((ImageAnalyzer.CountWhiteStonePixelsInShadow(NewScreenImage) >= 3 || ImageAnalyzer.CountTreesShadowsPixels(NewScreenImage) >= 60 || Changes < 100) && DirectionSteps > 1)
        //                    {
        //                        Program.LocationBorders.Add(Program.CurrentLocation);
        //                        DirectionsChangedTimeHistory.Add(DateTime.Now);
        //                        DirectionSteps = 0;
        //                        Direction = 1;
        //                    }
        //                }
        //                else
        //                {
        //                    DirectionSteps = 0;
        //                    Direction = 1;
        //                    DirectionsChangedTimeHistory.Add(DateTime.Now);
        //                }
        //            }

        //            if (CheckIfDirectionsFrequentlyChanged(DirectionsChangedTimeHistory))
        //            {
        //                Movement.StepNorth();
        //                Thread.Sleep(300);
        //                Program.IsSeatoTheWest = CheckifSeaExistOnTheWest(NewScreenImage);
        //                if (Program.IsSeatoTheWest == true)
        //                {
        //                    Movement.StepSouth();
        //                    Thread.Sleep(600);
        //                    Movement.StepSouth();
        //                    Thread.Sleep(600);
        //                    Movement.StepSouth();
        //                    Thread.Sleep(600);

        //                    Movement.StepWest();
        //                    Thread.Sleep(600);
        //                    Movement.StepWest();
        //                    Thread.Sleep(600);
        //                    Movement.StepWest();
        //                    Thread.Sleep(600);
        //                    Direction = 2;
        //                    //Movement.StepEast();
        //                    //Thread.Sleep(300);
        //                    //Program.IsSeatoTheEast = CheckifSeaExistOnTheEast(NewScreenImage);
        //                    //if (Program.IsSeatoTheEast == true)
        //                    //{
        //                    //    Direction = 3;
        //                    //}   
        //                }
        //                Console.WriteLine();
        //            }

        //            //if (Program.IsSomethingFound == false)
        //            //    AI.CheckifStuckAndChangeDirectionMap(ref Direction, ref DirectionSteps, ref Counter, ref IsStartedNewRound, NewScreenImage, PrevScreenImage);
        //            Thread.Sleep(500);
        //        }
        //        catch (Exception e)
        //        {
        //            Console.WriteLine(e.Message);
        //        }
        //    }
        //    else
        //    {
        //        Thread.Sleep(250);
        //    }
        //}

        //public void BeachMapGoGoGo(Color[,] GemLevelUpPlusIcon)
        //{
        //    bool IsMapDone = false;
        //    int Direction = 0;
        //    int Counter = 0;
        //    Program.IsReachedTown = false;
        //    bool IsStartedNewRound = false;

        //    var StartTime = DateTime.Now;
        //    //Start RF
        //    //System.Windows.Forms.SendKeys.SendWait("w");
        //    AI.TimeAddon = 0;
        //    Program.NumberPicksInARow = 0;
        //    Color[,] PrevScreenImage = Program.NewScreenImage;
        //    int DirectionSteps = 0;

        //    AI.LevelUpGems(GemLevelUpPlusIcon);

        //    Movement.ResetLocation();

        //    List<DateTime> DirectionsChangedTimeHistory = new List<DateTime>();
        //    while (IsMapDone == false)
        //    {
        //        if (Program.IsProgWorking == true)
        //        {
        //            Program.NumberPicksInARow = 0;
        //            Program.NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
        //            int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(Program.NewScreenImage, PrevScreenImage);
        //            if (Program.IsSomethingFound == false)
        //            {
        //                Program.NumberPicksInARow = 0;
        //                AI.BeachMapWhereToMoveAndGo(ref Direction, ref DirectionSteps, ref Counter, ref IsStartedNewRound, Program.NewScreenImage, PrevScreenImage, Changes, DirectionsChangedTimeHistory);
        //            }
        //            AI.DrinkFlasksIfNeeded(Program.NewScreenImage);
        //            PrevScreenImage = Program.NewScreenImage;
        //        }
        //        else
        //            Thread.Sleep(700);
        //        if ((DateTime.Now - StartTime).TotalMinutes > 6)
        //        {
        //            Program.ShowGraph = true;
        //            Console.WriteLine(DateTime.Now + " | Stuck recovery need");
        //            Console.ReadKey();
        //        }
        //    }
        //    Program.WriteLoopTimeMessage(StartTime, "| Reached Town, Took ");
        //}
    }
}
