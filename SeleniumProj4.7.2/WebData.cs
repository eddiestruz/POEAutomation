using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class PoeWebData
    {
        public static string FileName = @"C:\Users\Eddie\Documents\My Games\Path of Exile\JewelsUsed.txt";

        public static void GetUsageOfJewels()
        {
            SeleniumProj.PoeWiki PoeWiki = new SeleniumProj.PoeWiki();
            List<string> UniqueJewels = PoeWiki.OpenwebAndGetElementsToFile(@"https://pathofexile.gamepedia.com/List_of_unique_jewels");

            SeleniumProj.PoeNinja PoeNinja = new SeleniumProj.PoeNinja();
            List<string> ItemsUsagePercent = PoeNinja.OpenwebAndGetElementsToFile(@"https://poe.ninja/challenge/builds");

            Dictionary<string, double> UniqueJewelsUsagePercent = GetUsageToDictionary(UniqueJewels, ItemsUsagePercent);
            SortDictionary(UniqueJewelsUsagePercent);
            WriteDictionaryToFile(UniqueJewelsUsagePercent);
        }

        private static Dictionary<string, double> GetUsageToDictionary(List<string> UniqueJewels, List<string> ItemsUsagePercent)
        {
            Dictionary<string, double> UniqueJewelsUsagePercent = new Dictionary<string, double>();
            foreach (var UniqueJewel in UniqueJewels)
                AddToDictionary(ItemsUsagePercent ,UniqueJewelsUsagePercent, UniqueJewel);          
            return UniqueJewelsUsagePercent;
        }

        private static void SortDictionary(Dictionary<string, double> UniqueJewelsUsagePercent)
        {
            UniqueJewelsUsagePercent.ToList().Sort(
                    delegate (KeyValuePair<string, double> pair1,
                    KeyValuePair<string, double> pair2)
                    { return pair1.Value.CompareTo(pair2.Value); });
        }

        private static void WriteDictionaryToFile(Dictionary<string, double> UniqueJewelsUsagePercent)
        {
            string Txt = "";
            foreach (var UniqueJewel in UniqueJewelsUsagePercent)
                Txt += UniqueJewel.Key + " " + UniqueJewel.Value + "\n";
            File.AppendAllText(FileName, Txt);
        }

        private static void AddToDictionary(List<string> ItemsUsagePercent, Dictionary<string, double> UniqueJewelsUsagePercent, string UniqueJewel)
        {
            try
            {
                string Value = ItemsUsagePercent.Where(stringToCheck => stringToCheck.Contains(UniqueJewel)).ToList()[0];
                string[] Tag = Value.Replace("\r\n", "~").Replace("%","").Split('~');
                UniqueJewelsUsagePercent.Add(Tag[0], double.Parse(Tag[1]));
            }
            catch (Exception)
            {
            }
        }
    }
}
