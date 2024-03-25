using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class PoeTradeItems
    {
        public Dictionary<string, ItemStatisticData> itemsStats = new Dictionary<string, ItemStatisticData>();
        PoeTradePage poeTrade;
        string finalStr = "";
        public void getAllItems()
        {
            SeleniumProj.POENinja.MostUsedItems UsedItems = new SeleniumProj.POENinja.MostUsedItems();
            UsedItems.GetMostUsedItemst();

            poeTrade = new PoeTradePage(@"http://poe.trade/search", 150);

            for (int i = 0; i < UsedItems.UsedItems.Count; i++)
                getItemStats(UsedItems.UsedItems[i]);

            itemsStats = itemsStats.OrderBy(pair => pair.Value.AvTimeInMinutes10 ).Take(itemsStats.Count).ToDictionary(pair => pair.Key, pair => pair.Value);
            foreach (KeyValuePair<string, ItemStatisticData> entry in itemsStats)
                finalStr += "\n" + entry.Key + "\n" + entry.Value.ToString();

            File.AppendAllText(@"C:\Users\Eddie\Desktop\ItemsUsage.txt", finalStr);
        }
        public void getItemStats(string itemName)
        {
            ItemStatisticData itemStats = OpenPageSearchItemAndCalcPriceAndTime(itemName);
            while(itemsStats.ContainsKey(itemName))
                itemName += "I";
            itemsStats.Add(itemName, itemStats);
        }
        public ItemStatisticData OpenPageSearchItemAndCalcPriceAndTime(string ItemName)
        {
            int countries = 0;
            bool isok = false;
            while (!isok && countries < 2)
            {
                try
                {
                    poeTrade.Navigate("http://poe.trade/search");
                    Thread.Sleep(1000);
                    poeTrade.SearchItem(ItemName);
                    isok = true;
                }
                catch (Exception)
                {
                    countries++;
                    poeTrade = new PoeTradePage(@"http://poe.trade/search", 150);
                    Thread.Sleep(2000);
                }
            }
            return poeTrade.CalcAveragePriceAndSetTime();
        }
    }
}
