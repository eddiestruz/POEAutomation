using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEAutomation
{
    class FilesHandling
    {
        //public static void SetFilterToGrindRestartGameIfNeed()
        //{
        //    if (ChechWifFilterSetIsGrind() == false)
        //    {
        //        SwapFilterToGrind();
        //        Program.AI.PoeProccess.ReStartGameLoginAndStartNewInstanceUntilWorks();
        //    }
        //}

        public static bool ChechWifFilterSetIsGrind()
        {
            string line1 = File.ReadLines(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter").First();
            if (line1.Contains("#Full Grind Filter"))
                return true;
            return false;
        }

        public static void SwapFilterToGrind()
        {
            try
            {
                File.Delete(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter");
                Thread.Sleep(200);
                File.Copy(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilters\Eddie - FullGrind.filter", @"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter");
                Thread.Sleep(200);
            }
            catch (Exception e)
            {
                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", "ERROR! - " + e.Message + Environment.NewLine);
            }
        }

        public static void SwapFilterToEndGame()
        {
            try
            {
                File.Delete(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter");
                Thread.Sleep(200);
                File.Copy(@"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilters\Eddie - EndGame.filter", @"C:\Users\Eddie\Documents\My Games\Path of Exile\SwapFilter.filter");
            }
            catch (Exception e)
            {
                File.AppendAllText(@"C:\Users\Eddie\Desktop\BotRunnerLog.txt", "ERROR! - " + e.Message + Environment.NewLine);
            }
        }

        public static void ConvertFileToGrind(string usedFilterPath, string filePath)
        {
            var filterLines = File.ReadLines(filePath);
            var grindFilter = new List<string>();

            grindFilter.Add("Show");
            grindFilter.Add("Rarity >= Rare");
            grindFilter.Add("SetBorderColor 74 230 58 # auto");
            grindFilter.Add("SetBackgroundColor 74 230 58 # auto");
             
            grindFilter.Add("Show");
            grindFilter.Add("Class \"Currency\"");
            grindFilter.Add("SetFontSize 45");
            grindFilter.Add("SetTextColor 0 0 0 255");
            grindFilter.Add("SetBorderColor 74 230 58 # auto");
            grindFilter.Add("SetBackgroundColor 74 230 58 # auto");

            grindFilter.Add("Show");
            grindFilter.Add("Sockets 6");
            grindFilter.Add("SetBorderColor 74 230 58 # auto");
            grindFilter.Add("SetBackgroundColor 74 230 58 # auto");

            grindFilter.Add("Hide");
            grindFilter.Add("Rarity <= Magic");
            grindFilter.Add("Class \"Ring\" \"Amulet\"");

            bool include = true;
            bool? rarity = true;
            bool wantedClass = true;
            bool commentedRow = false;
            foreach (var line in filterLines)
            {
                var newLine = line;

                if (line.Contains("Show") && !line.Contains("#Show"))
                {
                    include = true;
                    rarity = null;
                    wantedClass = true;
                    commentedRow = false;
                }

                if (line.Contains("Rarity Rare") || line.Contains("Rarity <= Rare"))
                {
                    newLine = line.Replace("Rarity <= Rare", "Rarity Rare");
                    rarity = true;
                }

                if (line.Contains("#Show") || line.Contains("#Hide"))
                    commentedRow = true;


                if (line.Contains("ItemLevel <=") || line.Contains("AreaLevel <="))
                    include = false;

                if (line.Contains("Rarity <= Magic") || line.Contains("Rarity <= Normal") || line.Contains("Rarity Magic") || line.Contains("Rarity Normal"))
                    rarity = false;

                if (line.Contains("Class \"Utility Flasks") || line.Contains("Class \"Life Flask") || line.Contains("Class \"Hybrid Flask")
                    || line.Contains("Class \"Gold Flask"))
                    wantedClass = false;

                if (line.Contains("	BaseType \"Amethyst Flask\" \"Aquamarine Flask"))
                    wantedClass = false;

                if ((rarity == null || rarity == false) && wantedClass == false)
                    include = false;

                if (include && !commentedRow)
                {
                    if (line.Contains("SetBorderColor"))
                        newLine = "SetBorderColor 74 230 58 # auto";
                    if (line.Contains("SetBackgroundColor"))
                        newLine = "SetBackgroundColor 74 230 58 # auto";
                }

                if (line.Contains("LinkedSockets >="))
                {
                    newLine = line.Replace("4", "6").Replace("5", "6");
                }
                grindFilter.Add(newLine);
            }

            File.WriteAllLines(usedFilterPath, grindFilter);
        }
    }
}
