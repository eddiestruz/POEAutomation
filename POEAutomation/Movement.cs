using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation
{
    class Movement
    {
        public static void GoNorth()
        {
            GoNorth(5);
        }
        public static void GoNorth(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepNorth();
                Thread.Sleep(1000);
            }
        }
        public static void StepNorth()
        {
            MouseActions.ClickOnPoint(840, 100);
            Program.LastStep = "StepNorth";
            AddLocationToHistory(new Point(840, 100));
        }
        public static void GoSouth()
        {
            GoSouth(5);
        }
        public static void GoSouth(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepSouth();
                Thread.Sleep(1000);
            }
        }
        public static void StepSouth()
        {
            MouseActions.ClickOnPoint(840, 800);
            Program.LastStep = "StepSouth";
            AddLocationToHistory(new Point(840, 800));
        }
        public static void GoWest()
        {
            GoWest(5);
        }
        public static void GoWest(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepWest();
                Thread.Sleep(1000);
            }
        }
        public static void StepWest()
        {
            MouseActions.ClickOnPoint(200, 525);
            Program.LastStep = "StepWest";
            AddLocationToHistory(new Point(200, 525));
        }
        public static void GoEast()
        {
            GoEast(5);
        }
        public static void GoEast(int Sec)
        {
            for (int i = 0; i < Sec * 3; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepEast();
                Thread.Sleep(333);
            }
        }
        public static void StepEast()
        {
            MouseActions.ClickOnPoint(1400, 525);
            Program.LastStep = "StepEast";
            AddLocationToHistory(new Point(1400, 525));
        }
        public static void GoNorthWest()
        {
            GoNorthWest(5);
        }
        public static void GoNorthWest(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepNorthWest();
                Thread.Sleep(1000);
            }
        }
        public static void StepNorthWest()
        {
            MouseActions.ClickOnPoint(220, 110);
            Program.LastStep = "StepNorthWest";
            AddLocationToHistory(new Point(220, 110));
        }
        public static void GoNorthEast()
        {
            GoNorthEast(5);
        }
        public static void GoNorthEast(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepNorthEast();
                Thread.Sleep(1000);
            }
        }
        public static void StepNorthEast()
        {
            MouseActions.ClickOnPoint(1400, 100);
            Program.LastStep = "StepNorthEast";
            AddLocationToHistory(new Point(1400, 100));
        }
        public static void GoSouthWest()
        {
            GoSouthWest(5);
        }
        public static void GoSouthWest(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepSouthWest();
                Thread.Sleep(1000);
            }
        }
        public static void StepSouthWest()
        {
            MouseActions.ClickOnPoint(200, 880);
            Program.LastStep = "StepSouthWest";
            AddLocationToHistory(new Point(200, 880));
        }
        public static void GoSouthEast()
        {
            GoSouthEast(5);
        }
        public static void GoSouthEast(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepSouthEast();
                Thread.Sleep(1000);
            }
        }
        public static void StepSouthEast()
        {
            MouseActions.ClickOnPoint(1400, 800);
            Program.LastStep = "StepSouthEast";
            AddLocationToHistory(new Point(1400, 800));
        }

        //==============================================================
        public static void GoSouthWestAbove()
        {
            GoSouthWestAbove(5);
        }
        public static void GoSouthWestAbove(int Sec)
        {
            for (int i = 0; i < Sec; i++)
            {
                while (Program.IsProgWorking != true)
                    Thread.Sleep(1000);
                StepSouthWestAbove();
                Thread.Sleep(1000);
            }
        }
        public static void StepSouthWestAbove()
        {
            MouseActions.ClickOnPoint(60, 720);
            Program.LastStep = "StepSouthWestAbove";
            AddLocationToHistory(new Point(60, 720));
        }

        public static void UpdateCurrentLocation(int x, int y)
        {
            if (x != -1 && y != -1)
            {
                int Xiehasi = x - 470;
                int Yiehasi = y - 840;
                Program.CurrentLocation.X += Xiehasi;
                Program.CurrentLocation.Y += Yiehasi;
            }
        }
        public static void UpdateCurrentLocation(Point NewLocation)
        {
            if (NewLocation.X != -1 && NewLocation.Y != -1)
            {
                int Xiehasi = NewLocation.X - 470;
                int Yiehasi = NewLocation.Y - 840;
                Program.CurrentLocation.X += Xiehasi;
                Program.CurrentLocation.Y += Yiehasi;
            }
        }
        public static void ResetLocation()
        {
            Program.CurrentLocation = new Point(470, 840);
        }
        public static void AddLocationToHistory(Point StepLocation)
        {
            UpdateCurrentLocation(StepLocation);
            Program.LocationHisory.Add(Program.CurrentLocation);
        }
        public static void ReversLastStep()
        {
            int SleepTimeInMili = 2000;
            switch (Program.LastStep)
            {
                case "StepNorth":
                    Movement.StepSouth();
                    break;
                case "StepSouth":
                    Movement.StepNorth();
                    break;
                case "StepWest":
                    Movement.StepEast();
                    break;
                case "StepEast":
                    Movement.StepWest();
                    break;
                case "StepNorthEast":
                    Movement.StepWest();
                    break;
                case "StepNorthWest":
                    Movement.StepSouthWest();
                    break;
                case "StepSouthEast":
                    Movement.StepNorthWest();
                    break;
                case "StepSouthWest":
                    Movement.StepNorthEast();
                    break;
                case "StepSouthWestAbove":
                    Movement.StepNorthEast();
                    break;
                default:
                    SleepTimeInMili -= 2000; 
                    break;
            }
            Program.LastStep = "Reverse";
            Thread.Sleep(SleepTimeInMili);
        }
    }
}
