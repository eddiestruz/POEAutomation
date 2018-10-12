using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POEAutomation
{
    class AI
    {
        string ItemName;
        //Color[,] ItemArrRepresentation;

        static Color[,] CheckWhereIam = new Color[176, 371];
        public static int TimeAddon = 0;
        public AI()
        {

        }
        public AI(string ImagePAth)
        {
            ItemName = ImagePAth;
            //ItemArrRepresentation = ImageAnalyzer.GetSampledImagePresentationArr(ImagePAth);
        }
        public AI(string ImagePAth, int HieghtSampleRate, int WidthSampleRate)
        {
            ItemName = ImagePAth;
            //ItemArrRepresentation = ImageAnalyzer.GetSampledImagePresentationArr(ImagePAth, HieghtSampleRate, WidthSampleRate);
        }
        public static void CheckAndPickItemIfExistBasedOnGreenRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindGreenRowInImage(new object[] { NewScreenImage });
                //Pick it
                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    InvokeAndGetItem("FindGreenRowInImage", new Color[1, 1], 70, 5);

                //}
                //Program.IsSomethingFound = false;
            }
        }
        public static void CheckAndPickItemIfExistBasedOnGoldRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindGoldRowInImage(new object[] { NewScreenImage });
                //Pick it
                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    AI.OpenBoxAndKillMobs(ItemLocation, "FindGoldRowInImage");

                //}

            }
        }
        public static void CheckAndPickItemIfExistBasedOnPurpleRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindPurpleRowInImage(new object[] { NewScreenImage });
                //Pick it
                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    AI.OpenBoxAndKillMobs(ItemLocation, "FindPurpleRowInImage");
                //}

            }
        }
        public static void CheckAndPickItemIfExistBasedOnGrayRow(Color[,] NewScreenImage)
        {
            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                //Check if item Exist
                Point ItemLocation = ImageAnalyzer.FindGrayRowInImage(new object[] { NewScreenImage });
                //Pick it
                if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                    AI.OpenBoxAndKillMobs(ItemLocation, "FindGrayRowInImage");
                //}
            }
        }
        public static void OpenChestIfExist(Color[,] ThaScreenImage, Color[,] Chest)
        {

            if (Program.IsSomethingFound == false && Program.IsPickItemBlocked == false)
            {
                Point ChestLocation = ImageAnalyzer.CheckIfDarkAndWhitePixelsAreMatchingInScreen(new object[] { ThaScreenImage, Chest });
                if (ChestLocation.X != -1 && ChestLocation.Y != -1)
                {
                    InvokeAndGetItem("CheckIfDarkAndWhitePixelsAreMatchingInScreen", Chest, 23, 6);
                }
            }
        }
        private static void StartChecstRootin()
        {
            Thread.Sleep(500);
            Movement.StepNorth();
            Thread.Sleep(500);
            Movement.StepEast();
            Thread.Sleep(500);
            Movement.StepSouth();
            Thread.Sleep(500);
            Movement.StepWest();
            Thread.Sleep(500);
            Movement.StepWest();
            Thread.Sleep(500);
            Movement.StepSouth();
            Thread.Sleep(500);
        }
        public static void BeachMapWhereToMoveAndGo(ref int Direction, ref int DirectionSteps, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage, int Changes, List<DateTime> DirectionsChangedTimeHistory)
        {
            if (Program.IsSomethingFound == false)
            {
                Console.WriteLine("Direction =" + Direction + " Changes = " + Changes);
                try
                {
                    Program.NumberPicksInARow = 0;
                    if (Direction == 0)
                    {
                        Movement.StepWest();
                        DirectionSteps++;
                    }
                    if (Direction == 0 && Changes < 100 && DirectionSteps >= 2 || CheckifSeaExistOnTheWest(NewScreenImage) == true)
                    {
                        Program.LocationBorders.Add(Program.CurrentLocation);
                        Direction = 1;
                        DirectionSteps = 0;
                        DirectionsChangedTimeHistory.Add(DateTime.Now);
                    }
                    else if (Direction == 1)
                    {
                        //Console.WriteLine("East changes= " + Changes);
                        if (DirectionSteps < 7)
                        {
                            DirectionSteps++;
                            Movement.StepEast();
                            //if (AI.CheckifSandExistOnTheEast(NewScreenImage) == false || Changes < 300)
                            Program.IsSeatoTheEast = CheckifSeaExistOnTheEast(NewScreenImage);
                            if ((Program.IsSeatoTheEast || Changes < 100) && DirectionSteps > 1)
                            {
                                //Console.WriteLine("IsSeatoTheWest = " + IsSeatoTheEast);
                                Movement.StepWest();
                                Thread.Sleep(300);
                                Program.LocationBorders.Add(Program.CurrentLocation);
                                DirectionSteps = 0;
                                Direction = 2;
                                DirectionsChangedTimeHistory.Add(DateTime.Now);
                            }
                        }
                        else
                        {
                            DirectionSteps = 0;
                            Direction = 2;
                            DirectionsChangedTimeHistory.Add(DateTime.Now);
                        }
                    }
                    else if (Direction == 2)
                    {
                        if (DirectionSteps < 7)
                        {
                            //Console.WriteLine("west changes= " + Changes );
                            DirectionSteps++;
                            Movement.StepNorthWest();
                            //if (AI.CheckifSandExistOnTheWest(NewScreenImage) == false || Changes < 300)

                            if ((ImageAnalyzer.CountWhiteStonePixelsInShadow(NewScreenImage) >= 3 || ImageAnalyzer.CountTreesShadowsPixels(NewScreenImage) >= 60 || Changes < 100) && DirectionSteps > 1)
                            {
                                Program.LocationBorders.Add(Program.CurrentLocation);
                                DirectionsChangedTimeHistory.Add(DateTime.Now);
                                DirectionSteps = 0;
                                Direction = 1;
                            }
                        }
                        else
                        {
                            DirectionSteps = 0;
                            Direction = 1;
                            DirectionsChangedTimeHistory.Add(DateTime.Now);
                        }
                    }

                    if (CheckIfDirectionsFrequentlyChanged(DirectionsChangedTimeHistory))
                    {
                        Movement.StepNorth();
                        Thread.Sleep(300);
                        Program.IsSeatoTheWest = CheckifSeaExistOnTheWest(NewScreenImage);
                        if (Program.IsSeatoTheWest == true)
                        {
                            Movement.StepSouth();
                            Thread.Sleep(600);
                            Movement.StepSouth();
                            Thread.Sleep(600);
                            Movement.StepSouth();
                            Thread.Sleep(600);

                            Movement.StepWest();
                            Thread.Sleep(600);
                            Movement.StepWest();
                            Thread.Sleep(600);
                            Movement.StepWest();
                            Thread.Sleep(600);
                            Direction = 2;
                            //Movement.StepEast();
                            //Thread.Sleep(300);
                            //Program.IsSeatoTheEast = CheckifSeaExistOnTheEast(NewScreenImage);
                            //if (Program.IsSeatoTheEast == true)
                            //{
                            //    Direction = 3;
                            //}   
                        }
                        Console.WriteLine();
                    }

                    //if (Program.IsSomethingFound == false)
                    //    AI.CheckifStuckAndChangeDirectionMap(ref Direction, ref DirectionSteps, ref Counter, ref IsStartedNewRound, NewScreenImage, PrevScreenImage);
                    Thread.Sleep(500);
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
        public static bool CheckIfDirectionsFrequentlyChanged(List<DateTime> DirectionsChangedTimeHistory)
        {
            if (DirectionsChangedTimeHistory.Count > 5)
                if ((DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 1] - DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 2]).TotalSeconds < 5)
                    if ((DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 2] - DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 3]).TotalSeconds < 5)
                        if ((DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 3] - DirectionsChangedTimeHistory[DirectionsChangedTimeHistory.Count - 4]).TotalSeconds < 5)
                        {
                            DirectionsChangedTimeHistory.Clear();
                            return true;
                        }
            return false;
        }
        public static void MakeaDesitionWhereToMoveAndGo(ref int Direction, ref int Counter, ref bool IsStartedNewRound, bool IsReachedTown, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        {
            if (IsReachedTown == false && Program.IsSomethingFound == false)
            {
                try
                {
                    //Console.WriteLine(DateTime.Now + " |MakeaDesitionWhereToMoveAndGo Started");
                    Program.NumberPicksInARow = 0;
                    AI.MoveToTheDirectionsAndCheckifReachedTown(NewScreenImage, Direction);
                    Program.IsReachedTown = AI.CheckLoadingScreen(NewScreenImage);
                    if (Program.IsReachedTown == false && Program.IsSomethingFound == false)
                        AI.CheckifStuckAndChangeDirection(ref Direction, ref Counter, ref IsStartedNewRound, NewScreenImage, PrevScreenImage);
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
        public static void MoveToTheDirectionsAndCheckifReachedTown(Color[,] NewScreenImage, int Direction)
        {
            if (Direction == 1)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorthWest();
                //else
                //    Movement.StepEast();
            }
            if (Direction == 2)
            {
                if (CheckIfGrayOntheWest(NewScreenImage) == false)
                    Movement.StepWest();
                //else
                //    Movement.StepNorthWest();
            }
            if (Direction == 3)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorthWest();
                // else
                //     Movement.StepEast();
            }
            if (Direction == 4)
            {
                if (CheckIfGrayOntheNorth(NewScreenImage) == false)
                    Movement.StepNorth();
                //else
                //    Movement.StepEast();
            }
            if (Direction == 5)
                if (CheckIfGrayOntheEast(NewScreenImage) == false)
                    Movement.StepNorthEast();
            //else
            //    Movement.GoNorthWest();

            Thread.Sleep(300 + TimeAddon);
        }
        public static bool EnterTownIfReachedGate(Color[,] NewScreenImage, double SimiliarityPercent, int FromW, int ToW, int FromH, int ToH)
        {
            Color[,] HighGate = ImageAnalyzer.GetImage(@"HighGateBurn.jpg");
            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGate, SimiliarityPercent, FromW, ToW, FromH, ToH);
            if (Location.X != -1 && Location.Y != -1)
            {
                MouseActions.ClickOnPoint(Location.Y + 390, Location.X - 307);
                //MouseActions.ClickOnPoint(Location);
                Thread.Sleep(600);
                return true;
            }
            return false;
        }
        public static bool CheckIfInTown(Color[,] RFTown)
        {
            Color[,] ThaScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(ThaScreenImage, RFTown, 0.9, 1200, 1350, 940, 1020);
            if (Location.X != -1 && Location.Y != -1)
                Program.IsReachedTown = true;
            else
                Program.IsReachedTown = false;
            return Program.IsReachedTown;
        }
        public static bool WaitUntilInTown(Color[,] RFTown)
        {
            int tries = 0;
            bool IsInTown = false;
            while (IsInTown != true && tries < 10)
            {
                IsInTown = CheckIfInTown(Program.RFSkillIconInTown);
                if (IsInTown != true)
                    Thread.Sleep(500);
                else
                    return true;
                tries++;
            }
            return false;
        }
        public static bool CheckStashLoadedCorrectly(Color[,] SnapUpdatedScreen)
        {
            return !ImageAnalyzer.FindStashLoadingScreenMatchPercent(SnapUpdatedScreen, Program.StashTabLoadingImage);
        }
        public static bool CheckifInSarnTown()
        {
            SendKeys.SendWait("{TAB}");
            Thread.Sleep(200);
            MouseActions.SetCursorPos(600, 600);
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            SendKeys.SendWait("{TAB}");
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentRedText(NewScreenImage, Program.SarnTextInTown, 1, 0, 200, 1450, 1680);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                return true;
            return false;
        }
        public static void CheckifStuckAndChangeDirection(ref int Direction, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        {
            int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(NewScreenImage, PrevScreenImage);
            if (Changes < 300 && Direction == 1 && Counter > 1)
            {//direction =1 -> NW
                Counter = 0;
                if (CheckIfGrayOntheWest(NewScreenImage) == false)
                    Direction = 2;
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
                Thread.Sleep(300);
                if (CheckIfGrayOntheEast(NewScreenImage) == false)
                {
                    Movement.StepEast();
                    Thread.Sleep(100);
                }
                Counter = 0;

                Color[,] CheckWhereIAmNow = ImageAnalyzer.GetPartOfImage(NewScreenImage, 100, 471, 100, 276);
                double MatchPercent = ImageAnalyzer.FindImageInImageAtLocationMatchPercent(CheckWhereIam, CheckWhereIAmNow, 0, 0);
                if (MatchPercent >= 0.98)
                {
                    TimeAddon += 250;
                    Thread.Sleep(2000);
                    //if (CheckIfGrayOntheEast(NewScreenImage) == false)
                    //{
                    Movement.StepNorthEast();
                    Thread.Sleep(2000);
                    //}
                }

                Direction = 1;

                CheckWhereIam = CheckWhereIAmNow;
            }

            else if (Changes < 300)
                Counter++;
        }
        public static void CheckWhereThereIsSand(Color[,] NewScreenImage)
        {
            CheckifSandExistOnTheEast(NewScreenImage);
            CheckifSandExistOnTheWest(NewScreenImage);
            CheckifSandExistOnTheNorth(NewScreenImage);
            //CheckifSandExistOnTheSouth(NewScreenImage);
        }
        public static bool CheckifSandExistOnTheNorth(Color[,] NewScreenImage)
        {
            int SandCounter = 0;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[103, 1219]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[199, 1200]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[246, 1400]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[264, 1519]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[45, 1211]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[169, 1191]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[262, 1188]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[325, 1270]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[380, 1454]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[215, 969]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[442, 1075]))
                SandCounter++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[535, 1069]))
                SandCounter++;

            if (SandCounter >= 2)
                return true;
            return false;
        }
        public static bool CheckIfGrayOntheNorth(Color[,] Screen)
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
        public static bool CheckIfGrayOntheEast(Color[,] Screen)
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
        public static bool CheckIfGrayOntheWest(Color[,] Screen)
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
        public static bool CheckifSandExistOnTheEast(Color[,] NewScreenImage)
        {
            int SandCounter = 0;
            int CountDarks = 0;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[636, 1349]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[636, 1349]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[701, 1313]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[701, 1313]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[809, 1242]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[809, 1242]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[946, 1141]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[946, 1141]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[746, 1408]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[746, 1408]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[753, 1220]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[753, 1220]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[696, 1461]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[696, 1461]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[500, 1659]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[500, 1659]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[550, 1659]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[550, 1659]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[600, 1657]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[600, 1657]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[670, 1657]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[670, 1657]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[750, 1650]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[750, 1650]))
                CountDarks++;

            if (SandCounter >= 2)
                return true;
            if (CountDarks >= 9)
                return true;
            return false;
        }
        public static bool CheckifWetSandExistOnTheEast(Color[,] NewScreenImage)
        {
            int SandCounter = 0;
            int CountDarks = 0;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[636, 1349]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[636, 1349]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[701, 1313]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[701, 1313]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[809, 1242]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[809, 1242]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[946, 1141]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[946, 1141]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[746, 1408]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[746, 1408]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[753, 1220]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[753, 1220]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[696, 1461]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[696, 1461]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[500, 1659]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[500, 1659]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[550, 1659]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[550, 1659]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[600, 1657]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[600, 1657]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[670, 1657]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[670, 1657]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsWetSand(NewScreenImage[750, 1650]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[750, 1650]))
                CountDarks++;

            if (SandCounter >= 2)
                return true;
            //if (CountDarks >= 9)
            //    return true;
            return false;
        }
        public static bool CheckifSandExistOnTheWest(Color[,] NewScreenImage)
        {
            int SandCounter = 0;
            int CountDarks = 0;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[200, 803]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[200, 803]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[314, 663]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[314, 663]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[415, 531]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[415, 513]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[527, 390]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[527, 390]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[618, 273]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[618, 273]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[124, 687]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[124, 687]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[216, 565]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[216, 565]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[257, 394]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[257, 394]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[308, 260]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[308, 260]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[144, 119]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[144, 119]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[196, 277]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[196, 277]))
                CountDarks++;
            if (ImageAnalyzer.CheckIfPixelIsSand(NewScreenImage[61, 253]))
                SandCounter++;
            else if (ImageAnalyzer.CheckIfPixelIsDark(NewScreenImage[61, 253]))
                CountDarks++;

            if (SandCounter >= 2)
                return true;
            //if (CountDarks >= 9)
            //    return true;
            return false;
        }
        public static bool CheckifSeaExistOnTheWest(Color[,] NewScreenImage)
        {
            int SeaCounter = 0;
            for (int i = 0; i <= 50; i += 8)
            {
                if (ImageAnalyzer.CheckIfPixelIsSea(NewScreenImage[750 + i, 8]))
                    SeaCounter++;
            }

            if (SeaCounter >= 3)
                return true;

            return false;
        }
        public static bool CheckifSeaExistOnTheEast(Color[,] NewScreenImage)
        {
            int SeaCounter = 0;
            for (int i = 0; i <= 500; i += 40)
            {
                if (ImageAnalyzer.CheckIfPixelIsSea(NewScreenImage[300 + i, 1480]))
                    SeaCounter++;
            }

            if (SeaCounter >= 3)
                return true;

            return false;
        }
        public static void CheckifStuckAndChangeDirectionMap(ref int Direction, ref int DirectionSteps, ref int Counter, ref bool IsStartedNewRound, Color[,] NewScreenImage, Color[,] PrevScreenImage)
        {
            int Changes = ImageAnalyzer.GetNumberChangesInViewBorders(NewScreenImage, PrevScreenImage);
            //Thread.Sleep(1000);
            if (Changes < 300 && Direction == 0 && Counter > 1)
            {
                Counter = 0;
                Direction = 1;
            }
            if (Changes < 300 && Direction == 1 && Counter > 1)
            {
                Counter = 0;
                Direction = 2;
            }
            else if (Changes < 300 && Direction == 2 && Counter > 1)
            {
                Counter = 0;
                Direction = 3;
            }
            else if (Changes < 300 && Direction == 3 && Counter > 1)
            {
                Counter = 0;
                Direction = 4;
            }
            else if (Changes < 300 && Direction == 4 && Counter > 1)
            {
                Counter = 0;
                Direction = 5;
            }
            else if (Changes < 300 && Direction == 5 && Counter > 1)
            {
                Thread.Sleep(300);
                Movement.StepEast();
                Thread.Sleep(100);
                Counter = 0;

                Color[,] CheckWhereIAmNow = ImageAnalyzer.GetPartOfImage(NewScreenImage, 100, 471, 100, 276);
                double MatchPercent = ImageAnalyzer.FindImageInImageAtLocationMatchPercent(CheckWhereIam, CheckWhereIAmNow, 0, 0);
                if (MatchPercent >= 0.98)
                {
                    TimeAddon += 250;
                    Thread.Sleep(2000);
                    Movement.StepNorthEast();
                    Thread.Sleep(2000);
                }

                Direction = 1;

                CheckWhereIam = CheckWhereIAmNow;
            }

            else if (Changes < 300)
                Counter++;
        }
        public static bool CheckLoadingScreen(Color[,] ScreenImage)
        {
            Color[,] LoadingScreenId = ImageAnalyzer.GetImage(@"LoadingScreenGoldenShape2.jpg");
            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(ScreenImage, LoadingScreenId, 0.95, 570, 1110, 770, 840);
            if (Location.X != -1 && Location.Y != -1)
                return true;
            return false;
        }
        public static bool HighGateDoStashActions()
        {
            List<Item> ItemList = Inventory.EmptyInventoryItemsToStushes(Program.StashVerification);
            Inventory.IdentifyItems(ItemList);
            bool IsOK = Inventory.VerifyStashStillOpen(Program.StashVerification);
            if (IsOK)
            {
                StashHandle.ExitStash();
                HighGateClickOnVendor();
                IsOK = VendorSelectSellItems();
                if (IsOK == true)
                {
                    Inventory.SellItems(ItemList);
                }
            }
            return IsOK;
        }
        public static bool SarnDoStashActions()
        {
            List<Item> ItemList = Inventory.EmptyInventoryItemsToStushes(Program.StashVerification);
            Inventory.IdentifyItems(ItemList);
            bool IsOK = Inventory.VerifyStashStillOpen(Program.StashVerification);
            if (IsOK)
            {
                StashHandle.ExitStash();
                SarnClickOnVendor();
                IsOK = VendorSelectSellItems();
                if (IsOK == true)
                {
                    Inventory.SellItems(ItemList);
                }
            }
            return IsOK;
        }
        public static bool SarnClickOnVendor()
        {
            MouseActions.ClickOnPoint(1100, 250);
            Thread.Sleep(2000);
            MouseActions.ClickOnPoint(750, 200);
            Thread.Sleep(2000);
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point VendorLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.VendorHarganImg, 0, 400, 600, 1000);
            if (VendorLocation.X == -1 && VendorLocation.Y == -1)
                return false;
            MouseActions.ClickOnPoint(VendorLocation);
            Thread.Sleep(2000);
            return true;
        }
        public static bool HighGateClickOnVendor()
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point VendorLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.VendorPetrusAndVanjaImg, 0, 700, 300, 700);
            if (VendorLocation.X == -1 && VendorLocation.Y == -1)
                return false;
            MouseActions.ClickOnPoint(VendorLocation);
            Thread.Sleep(2000);
            return true;
        }
        public static bool VendorSelectSellItems()
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point VendorSellItemOptionLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.VendorSellItemsImg, 150, 400, 730, 950);
            if (VendorSellItemOptionLocation.X == -1 && VendorSellItemOptionLocation.Y == -1)
                return false;
            MouseActions.ClickOnPoint(VendorSellItemOptionLocation, 30, 5);

            return Inventory.WaitUntilAcceptBtnAppears();
        }
        public static bool HighGateClickOnStush()
        {
            bool Isok = false;
            //Thread.Sleep(5000);
            Movement.StepWest();
            Thread.Sleep(3000);
            Movement.StepWest();
            Thread.Sleep(3000);

            Color[,] StushImg = ImageAnalyzer.GetImage(@"Stush.jpg");
            Color[,] StashVerification = ImageAnalyzer.GetImage(@"IsStashOpenVerification.jpg");
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Color[,] HighGateStep1 = ImageAnalyzer.GetImage(@"HighGateStep1.jpg");

            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGateStep1, 0.85, 500, 800, 200, 350);
            if (Location.X != -1 && Location.Y != -1)
            {
                MouseActions.ClickOnPoint(Location.Y + 990 - 597, Location.X - 268 + 90);
                //Console.WriteLine(DateTime.Now + " | Stush Found");
            }
            else
            {
                Movement.StepWest();
                Thread.Sleep(3000);
                Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGateStep1, 0.85, 500, 800, 200, 350);
                if (Location.X != -1 && Location.Y != -1)
                {
                    MouseActions.ClickOnPoint(Location.Y + 990 - 597, Location.X - 268 + 90);
                    //Console.WriteLine(DateTime.Now + " | Stush Found");
                }
            }

            Thread.Sleep(2000);
            bool IsStashok = StashHandle.OpenStash(StushImg, StashVerification);
            //Console.WriteLine(DateTime.Now + " |OpenStash Done bool result = " + IsStashok);

            //StashHandle.ExitStash();
            //MouseActions.ClickOnPoint(1325, 125);

            Thread.Sleep(2000);
            return Isok;
        }
        public static void HighGateFromStushClickOnWayPoint()
        {
            MouseActions.ClickOnPoint(1501, 184);
            Thread.Sleep(3500);
        }
        public static bool HighGateFromVendorClickOnWayPoint()
        {
            MouseActions.ClickOnPoint(1600, 500);
            MouseActions.ClickOnPoint(1600, 500);
            Thread.Sleep(3500);

            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point WPLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage, Program.WayPointImg, 0, 700, 1000, 1680);
            if (WPLocation.X == -1 || WPLocation.Y == -1)
                return false;
            MouseActions.ClickOnPoint(WPLocation, 50, 20);
            Thread.Sleep(3000);
            return true;
        }
        public static void HighGateClickOnWayPoint(Color[,] HighGateStep1)
        {
            Thread.Sleep(5000);
            Movement.StepWest();
            Thread.Sleep(3000);
            Movement.StepWest();
            Thread.Sleep(3000);

            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());

            //Get To Center of HighGate
            Point Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGateStep1, 0.85, 500, 800, 200, 350);
            if (Location.X != -1 && Location.Y != -1)
                MouseActions.ClickOnPoint(Location.Y + 990 - 597, Location.X - 268 + 90);
            else
            {
                Movement.StepWest();
                Thread.Sleep(3000);
                Location = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, HighGateStep1, 0.85, 500, 800, 200, 350);
                if (Location.X != -1 && Location.Y != -1)
                    MouseActions.ClickOnPoint(Location.Y + 990 - 597, Location.X - 268 + 90);
            }

            Thread.Sleep(2000);
            MouseActions.ClickOnPoint(1325, 125);
            Thread.Sleep(2000);

        }
        public static bool HideOutClickOnStash(Color[,] StashImg, Color[,] StashVerification)
        {
            bool Isok = false;
            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            bool IsStashok = StashHandle.OpenStash(StashImg, StashVerification, 0, NewScreenImage.GetLength(0), 0, NewScreenImage.GetLength(1));
            //Console.WriteLine(DateTime.Now + " |OpenStash Done bool result = " + IsStashok);
            return Isok;
        }
        public static bool OpenBloodEqueducNewInstance()
        {
            //Hold Ctrl and Click on Area
            KeysPressing.PressCtrlDown();
            MouseActions.ClickOnPoint(255, 490);
            KeysPressing.ReleaseCtrlUp();

            bool IsAllOK = OpenNewInstance();
            //Wait for Loading
            Thread.Sleep(5000);
            return IsAllOK;
        }
        public static bool OpenNewInstance()
        {
            bool IsNewInstanceStarted = false;
            int Tries = 0;
            while (IsNewInstanceStarted != true && Tries < 5)
            {
                IsNewInstanceStarted = ClickOnNewInstance();
                if (IsNewInstanceStarted != true)
                {
                    Tries++;
                    Thread.Sleep(2000);
                }
                else
                    return true;
            }
            return false;
        }
        public static bool ClickOnNewInstance()
        {
            bool IsBtnFound = false;
            int tries = 0;
            while (IsBtnFound != true && tries < 10)
            {
                MouseActions.SetCursorPosProtected(770, 770);
                Thread.Sleep(300);
                Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Point NewInstanceBtn = ImageAnalyzer.FindImageInImageMatchPercent(Screen, Program.NewInstanceBtn, 300, 700, 0, 730);
                tries++;
                if (NewInstanceBtn.X != -1 && NewInstanceBtn.Y != -1)
                {
                    IsBtnFound = true;
                    Thread.Sleep(300);
                    MouseActions.DoubleClickOnPoint(NewInstanceBtn, 70, 30);
                }
            }
            if (tries >= 10)
            {
                MouseActions.DoubleClickOnPoint(400, 330);
                Thread.Sleep(100);
                MouseActions.DoubleClickOnPoint(400, 330);
                Thread.Sleep(100);
            }
            MouseActions.SetCursorPosProtected(770, 770);
            Thread.Sleep(100);
            Color[,] ScreenAfter = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point NewInstantcButtonPoint = ImageAnalyzer.FindImageInImageMatchPercent(ScreenAfter, Program.NewInstanceBtn, 300, 700, 0, 730);
            if (NewInstantcButtonPoint.X != -1 && NewInstantcButtonPoint.Y != -1)//If still exist it means the button didnt pressed
                return false;
            return true;
        }
        public static void DrinkFlasksIfNeeded(Color[,] NewScreenImage)
        {
            DrinkFlaskOneIfLostMoreThanHalfLife(NewScreenImage);
            DrinkFlaskTwoIfLostMoreThanHalfLife(NewScreenImage);
        }
        public static void DrinkFlaskOneIfLostMoreThanHalfLife(Color[,] NewScreenImage)
        {
            if (ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[900, 80]) == false && ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[900, 100]) == false && ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[900, 120]) == false)
                if ((DateTime.Now - Program.FlaskOneLastDrinkTime).Seconds > 5)
                {
                    Program.FlaskOneLastDrinkTime = DateTime.Now;
                    System.Windows.Forms.SendKeys.SendWait("1");
                }

        }
        public static void DrinkFlaskTwoIfLostMoreThanHalfLife(Color[,] NewScreenImage)
        {
            if (ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[940, 80]) == false && ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[940, 100]) == false && ImageAnalyzer.CheckIfPixelIsRed(NewScreenImage[940, 120]) == false)
            {
                if ((DateTime.Now - Program.FlaskTwoLastDrinkTime).Seconds > 2)
                {
                    Program.FlaskTwoLastDrinkTime = DateTime.Now;

                    System.Windows.Forms.SendKeys.SendWait("2");
                    System.Windows.Forms.SendKeys.SendWait("3");
                    System.Windows.Forms.SendKeys.SendWait("a");
                }
            }
        }
        public static bool ReachWPInTownFromAnywhereAndStartNEwInstance()
        {
            bool IsOk = AI.ReachWPInTownFromAnywhere();
            Thread.Sleep(1000);
            if (IsOk == true)
                IsOk = AI.OpenBloodEqueducNewInstance();
            return true;
        }
        public static bool ReachWPInTownFromAnywhere()
        {
            Console.WriteLine(DateTime.Now + " | ReachWPInTownFromAnywhere Activated");

            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            //Go to uper location of town
            Movement.GoNorth(7);
            //Go to rightest uper location
            Movement.GoEast(13);
            //start moving forward low left-where the WP should be
            Movement.GoSouthWestAbove(7);
            //move a bit higher than low-left
            Movement.StepSouthWestAbove();
            Point LocationWP = new Point(-1, -1);
            int counter = 0;
            //Go step by step and search the WP
            while (LocationWP.X == -1 && LocationWP.Y == -1 && counter < 20)
            {

                NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                LocationWP = ImageAnalyzer.CheckIfImageIsWInRange(NewScreenImage, 280, 800, 520, 720);

                if (LocationWP.X == -1 && LocationWP.Y == -1)
                {
                    Movement.StepSouthWest();
                }
                counter++;
            }
            MouseActions.ClickOnPoint(LocationWP);
            Thread.Sleep(1000);
            //Click on WP again
            NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            LocationWP = ImageAnalyzer.CheckIfImageIsWInRange(NewScreenImage, 280, 800, 520, 1200);
            MouseActions.ClickOnPoint(LocationWP);
            Thread.Sleep(3000);

            Console.WriteLine(DateTime.Now + " | ReachWPInTownFromAnywhere Was Done");
            if (LocationWP.X != -1 && LocationWP.Y != -1)
                return true;
            return false;
        }
        public static bool ReachWPInSarnFromAnywhereAndStartNEwInstance()
        {
            Console.WriteLine(DateTime.Now + " | ReachWPInSarnFromAnywhere Activated");
            Movement.GoEast(7);
            bool Isok = OpenNewInstanceFromSarn();
            Console.WriteLine(DateTime.Now + " | ReachWPInSarnFromAnywhere Was Done");
            return Isok;
        }
        public static bool ReachStashInTownFromAnywhere(Color[,] StashImg, Color[,] StashVerification)
        {
            Console.WriteLine(DateTime.Now + " | ReachStashInTownFromAnywhere Activated");

            Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point LocationWP = new Point(-1, -1);
            //Thread.Sleep(4000);
            int counter = 0;
            Point LocationStash = new Point(-1, -1);
            while (LocationStash.X == -1 && LocationStash.Y == -1 && counter < 20)
            {
                Movement.StepSouthWest();
                Thread.Sleep(1000);
                NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                LocationStash = ImageAnalyzer.CheckIfImageIsWInRange(StashImg, 0, 1000, 0, 1500);
                counter++;
            }
            MouseActions.ClickOnPoint(LocationWP);
            Thread.Sleep(3000);

            //Go Stash
            counter = 0;
            bool IsStashok = false;
            while (IsStashok != true && counter < 20)
            {
                NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                IsStashok = StashHandle.OpenStash(StashImg, StashVerification);
                StashHandle.TryOpenStashOnce(NewScreenImage, StashImg, StashVerification, 0, 1000, 0, 1500);
                if (LocationWP.X == -1 && LocationWP.Y == -1)
                {
                    Movement.StepSouthWest();
                }
                counter++;
            }

            Console.WriteLine(DateTime.Now + " | ReachStashInTownFromAnywhere Was Done");
            if (LocationWP.X != -1 && LocationWP.Y != -1)
                return true;
            return false;
        }
        public static void GetMapToInventory(Color[,] BitchMapItemImg, Color[,] StashDropDownImage)
        {
            StashHandle.OpenStushesListAndScrollDown(StashDropDownImage);
            StashHandle.SelectStushMouseClick(-1);
            Thread.Sleep(2000);
            Color[,] Screen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(Screen, BitchMapItemImg, 0.98, 0, 600, 170, 750);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(200);
            StashHandle.ExitStash();
        }
        public static void GetMapFromInventory(Color[,] BitchMapItemImg, Color[,] StashDropDownImage)
        {
            //w1000 h500
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(ScreenImage, BitchMapItemImg, 0.95, 1085, 1550, 559, 1000);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(100);
        }
        public static void ClickActivateMapDevice(Color[,] InMapDeviceActivationBtnImg)
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercent(ScreenImage, InMapDeviceActivationBtnImg, 300, 700, 400, 900);
            ItemHandle.GetItemusingCtrlKey(MapLocation);
            Thread.Sleep(100);
        }
        public static void EnterMap(Color[,] InMapDeviceActivationBtnImg)
        {
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, InMapDeviceActivationBtnImg, 0.9);
            MouseActions.ClickOnPoint(MapLocation);
            Thread.Sleep(100);
        }
        [STAThread]
        public static void InvokeAndGetItem(string MethodeName, Color[,] ImageToSearch, int Yaddon, int Xaddon)
        {

            Point ItemLocation = new Point(0, 0);
            int tries = 0;
            if (Program.IsPickItemBlocked != true)
            {
                Program.IsSomethingFound = true;
                while (ItemLocation.X != -1 && ItemLocation.Y != -1 && tries < 40)
                {
                    Color[,] FreshScreen = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    object[] ObjsToPass = new object[] { FreshScreen, ImageToSearch };
                    ItemLocation = (Point)typeof(ImageAnalyzer).GetMethod(MethodeName).Invoke(new ImageAnalyzer(), new object[] { (object)ObjsToPass });
                    if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                        MouseActions.ClickOnPoint(ItemLocation.Y + Yaddon, ItemLocation.X + Xaddon);
                    tries++;
                    Thread.Sleep(150);
                }
                Program.IsSomethingFound = false;
                if (tries >= 40)
                {
                    int ItemsAmountInInventory = Inventory.OpenGetAMountOfItemsInInventoryAndClose();
                    if (ItemsAmountInInventory >= 24)
                    {
                        Console.WriteLine("Tries Higher than 40, Inventory full, will go to town to empty stash: ");
                        Program.IsTooManyPicks = true;
                        Program.IsPickItemBlocked = true;
                        Thread.Sleep(10000);
                    }
                    else
                    {
                        Console.WriteLine("Tries Higher than 40, Inventory emtpy, will continue without pick items for 9sec: ");
                        StopPickingItemsForAFewSec(9);
                    }
                    tries = 0;
                    Program.NumberPicksInARow = 0;
                }
                //Console.WriteLine("InvokeAndGetItem: " + MethodeName + " set to False");
            }
        }
        public static void OpenBoxAndKillMobs(Point ItemLocation, string MethodeName)
        {
            if (Program.IgnoreBoxes != true)
            {
                Program.IsSomethingFound = true;
                //Console.WriteLine(MethodeName + " Activated");
                //ImageAnalyzer Analyzer = new ImageAnalyzer();
                bool IsBoxStillOpen = true;
                for (int i = 0; i < 15; i++)
                {
                    object[] ObjsToPass = new object[] { ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen()) };
                    ItemLocation = (Point)typeof(ImageAnalyzer).GetMethod(MethodeName).Invoke(new ImageAnalyzer(), new object[] { (object)ObjsToPass });

                    if (ItemLocation.X != -1 && ItemLocation.Y != -1)
                        MouseActions.ClickOnPoint(ItemLocation.Y + 130, ItemLocation.X + 5);
                    else
                        IsBoxStillOpen = false;
                    Thread.Sleep(200);
                }
                if (IsBoxStillOpen == true)
                    StartChecstRootin();
                if (IsBoxStillOpen == true)
                    Program.CountBoxLoopTries++;
                if (Program.CountBoxLoopTries > 4)
                {
                    Program.IsSomethingFound = false;
                    Thread.Sleep(25000);
                    Program.IgnoreBoxes = false;
                    Program.CountBoxLoopTries = 0;
                }
                Program.IsSomethingFound = false;
            }
        }
        public static void StopPickingItemsForAFewSec(int SleepSecTime)
        {
            //Program.IsTooManyPicks = true;
            Program.IsPickItemBlocked = true;
            Thread.Sleep(SleepSecTime * 1000);
            Program.IsPickItemBlocked = false;
            //Program.IsTooManyPicks = false;
        }
        public static void LevelUpGems(Color[,] GemLevelUpPlusIcon)
        {
            Point MapLocation = new Point(0, 0);
            int counter = 0;
            while (MapLocation.X != -1 && MapLocation.Y != -1 && counter < 10)
            {
                Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(NewScreenImage, GemLevelUpPlusIcon, 0.95, 0, 400, 1580, NewScreenImage.GetLength(1));
                MouseActions.ClickOnPoint(MapLocation.Y, MapLocation.X);
                Thread.Sleep(50);
                MouseActions.ClickOnPoint(MapLocation.Y + 30, MapLocation.X);
                Thread.Sleep(50);
                MouseActions.SetCursorPosProtected(800, 800);
                Thread.Sleep(100);
                counter++;
            }
        }
        public static bool OpenPortal()
        {
            bool IsPortalFound = false;
            Inventory.OpenInventory();
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImage(ScreenImage, Program.PortalScrollImg);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                IsPortalFound = true;
            MouseActions.RightClickOnPoint(MapLocation);
            Thread.Sleep(200);
            Inventory.CloseInventory();
            Thread.Sleep(500);
            return IsPortalFound;
        }
        public static bool EnterSarnPortal()
        {
            bool IsPortalFound = false;
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.SarnPortalImg, 100, 950, 100, 1550);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                IsPortalFound = true;
            else
                return false;
            int TriesToEnterPortal = 0;
            while (MapLocation.X != -1 && MapLocation.Y != -1 && TriesToEnterPortal < 5)
            {
                if (AI.CheckIfInTown(Program.RFSkillIconInTown) == false)
                    MouseActions.ClickOnPoint(MapLocation);
                Thread.Sleep(200);
                ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.SarnPortalImg, 100, 950, 100, 1550);
                TriesToEnterPortal++;
            }
            if (TriesToEnterPortal > 4)
                return false;

            bool IsInTown = WaitUntilTownWillLoad();
            return IsPortalFound && IsInTown;
        }
        public static bool WaitUntilTownWillLoad()
        {
            bool IsInTown = false;
            //int tries = 0;
            //while (IsInTown != true && tries <= 10)
            //{
            IsInTown = AI.CheckIfInTown(Program.RFSkillIconInTown);
            Thread.Sleep(500);
            //    tries++;
            //}
            return IsInTown;
        }
        public static bool GoToSarnAndOpenStash(Color[,] StashImg, Color[,] StashVerification)
        {
            AI.OpenPortal();
            bool IsInTown = AI.EnterSarnPortal();
            if (IsInTown == false)
                return false;
            //Go near Stash
            MouseActions.ClickOnPoint(300, 400);
            Thread.Sleep(3000);

            bool IsOk = StashHandle.OpenStash(StashImg, StashVerification, 150, 400, 300, 800);
            return IsOk;
        }
        public static bool EnterSarnPortalFromVendor()
        {
            MouseActions.ClickOnPoint(800, 520);
            Thread.Sleep(500);
            Movement.StepSouth();
            Thread.Sleep(1500);
            Movement.StepSouth();
            Thread.Sleep(1500);
            Movement.StepSouthEast();
            Thread.Sleep(1500);
            Movement.StepSouthEast();
            Thread.Sleep(1500);
            Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
            Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.BloodAqueductPortal);
            MouseActions.ClickOnPoint(MapLocation);
            Thread.Sleep(5000);
            if (MapLocation.X != -1 && MapLocation.Y != -1)
                return true;
            return false;
        }
        public static bool EnterBloodAqueductPortalFromAnywhereOrOpenNewInstance()
        {
            bool IsPortalFound = false;
            int tries = 0;
            int bigtry = 0;
            while (IsPortalFound != true && bigtry < 2)
            {
                while (IsPortalFound != true && tries < 6)
                {
                    Movement.StepSouthEast();
                    Thread.Sleep(1000);
                    Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.BloodAqueductPortal);
                    if (MapLocation.X != -1 && MapLocation.Y != -1)
                    {
                        MouseActions.ClickOnPoint(MapLocation);
                        Thread.Sleep(2000);
                        ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                        MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.BloodAqueductPortal);
                        MouseActions.ClickOnPoint(MapLocation);
                        Thread.Sleep(5000);
                        IsPortalFound = true;
                    }
                    tries++;
                }
                tries = 0;
                while (IsPortalFound != true && tries < 2)
                {
                    Point MapLocation;
                    Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    //Check if Waypoint Visible
                    MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.WayPointImg);
                    if (MapLocation.X != -1 && MapLocation.Y != -1)
                    {
                        //Go near WayPoint
                        MouseActions.ClickOnPoint(MapLocation, 240, 0);
                        Thread.Sleep(2000);
                        //Check if Portal visible now
                        ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                        MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.BloodAqueductPortal);
                        if (MapLocation.X != -1 && MapLocation.Y != -1)
                        {
                            MouseActions.ClickOnPoint(MapLocation, 30, 7);
                            Thread.Sleep(5000);
                        }
                        else
                        {
                            //Click on portal via waypoint coordinations
                            MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.WayPointImg);
                            if (MapLocation.X != -1 && MapLocation.Y != -1)
                            {
                                MouseActions.ClickOnPoint(MapLocation, 200, -412);
                                Thread.Sleep(5000);
                            }
                        }
                    }
                    IsPortalFound = !CheckIfInTown(Program.RFSkillIconInTown);
                }
                bigtry++;
            }
            if (IsPortalFound != true)
            {
                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", DateTime.Now + " |Sarn Portal not found anywhere will open new instance" + Environment.NewLine);
                OpenNewInstanceFromSarn();
            }
            return IsPortalFound;
        }
        public static bool OpenNewInstanceFromSarn()
        {
            int tries2 = 0;
            bool IsWPFOund = false;
            while (IsWPFOund != true && tries2 < 10)
            {
                Movement.StepSouthEast();
                Thread.Sleep(1000);
                Color[,] ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Point MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.WayPointImg);
                if (MapLocation.X != -1 && MapLocation.Y != -1)
                {
                    IsWPFOund = true;
                    MouseActions.ClickOnPoint(MapLocation);
                    Thread.Sleep(3000);
                    ScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                    MapLocation = ImageAnalyzer.FindImageInImageMatchPercentIgnoreDark(ScreenImage, Program.WayPointImg);
                    MouseActions.ClickOnPoint(MapLocation);
                    Thread.Sleep(1000);
                    //Click on "Act 9"
                    MouseActions.DoubleClickOnPoint(371, 161);
                    Thread.Sleep(300);
                }
            }
            IsWPFOund = OpenBloodEqueducNewInstance();
            return IsWPFOund;
        }
        public static bool GoToSarnEmptyStashAndBack(Color[,] StashImg, Color[,] StashVerification)
        {
            bool IsAllGood = AI.GoToSarnAndOpenStash(StashImg, StashVerification);
            if (IsAllGood == true)
            {
                IsAllGood = AI.SarnDoStashActions();
                if (IsAllGood == true)
                {
                    IsAllGood = AI.EnterSarnPortalFromVendor();
                    if (IsAllGood == false)
                    {
                        AI.CheckIfDestroyBtnAppearedAndClickOnIt();
                        AI.EnterBloodAqueductPortalFromAnywhereOrOpenNewInstance();
                        System.Windows.Forms.SendKeys.SendWait("w");
                        return true;
                    }
                }
                else if (IsAllGood == false)
                {
                    AI.CheckIfDestroyBtnAppearedAndClickOnIt();
                    AI.EnterBloodAqueductPortalFromAnywhereOrOpenNewInstance();
                    System.Windows.Forms.SendKeys.SendWait("w");
                    return true;
                }
            }
            bool IsStillInTown = AI.CheckIfInTown(Program.RFSkillIconInTown);
            if (IsStillInTown == true)
            {
                IsAllGood = AI.EnterBloodAqueductPortalFromAnywhereOrOpenNewInstance();
                System.Windows.Forms.SendKeys.SendWait("w");
            }
            return IsAllGood;
        }
        public static bool CheckIfDestroyBtnAppearedAndClickOnIt()
        {
            bool IsBtnVisible = true;
            bool IsBtnWasVisible = false;
            while (IsBtnVisible == true)
            {
                Color[,] NewScreenImage = ImageAnalyzer.GetImage(ImageAnalyzer.SnapScreen());
                Point DestroyBtnLocation = ImageAnalyzer.FindImageInImageMatchPercent(NewScreenImage, Program.DestroyItemBtnImg, 850, 1100, 450, 580);
                if (DestroyBtnLocation.X != -1 && DestroyBtnLocation.Y != -1)
                {
                    MouseActions.ClickOnPoint(DestroyBtnLocation, 10);
                    IsBtnWasVisible = true;
                    Thread.Sleep(100);
                }
                else
                    IsBtnVisible = false;
            }
            return IsBtnWasVisible;
        }
    }
}
