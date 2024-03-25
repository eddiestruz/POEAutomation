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
    public abstract class WebFactory
    {
        public string FileName = @"C:\Users\Eddie\Documents\My Games\Path of Exile\ItemsUsed.txt";
        public IWebDriver driver;

        public IWebDriver WebSitesDoPreRunStuff(string URL)
        {
            driver = Web3Functions.CreateDriverAndGoToURL(URL);
            Thread.Sleep(4000);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
            Console.WriteLine(URL + " Loaded Succeffully");
            return driver;
        }
        public string GetItemData(IWebElement item)
        {
            string Txt = "";
            var rx = new System.Text.RegularExpressions.Regex("\r\n");
            string[] itemvars = rx.Split(item.Text);
            string ItemName = itemvars[0];
            string ItemUsePercent = itemvars[1].Replace("%", "");
            object ItemObject = new object[] { ItemName, ItemUsePercent };

            Txt += ItemName + " " + ItemUsePercent + Environment.NewLine;
            return Txt;
        }

        public List<string> OpenwebAndGetElementsToFile(string URL,string TableCssSelector,string ElementCssSelector)
        {
            WebSitesDoPreRunStuff(URL);

            IWebElement UsedItemsFilter = driver.FindElement(By.CssSelector(TableCssSelector));
            var UsedItemList = UsedItemsFilter.FindElements(By.CssSelector(ElementCssSelector));

            List<string> ItemsList = new List<string>();
            string Txt = "";
            foreach (var item in UsedItemList)
            {
                Console.WriteLine(item.Text);
                Txt += item.Text;
                ItemsList.Add(item.Text);
            }
            Dispose();
            File.AppendAllText(FileName, Txt);
            return ItemsList;
        }
        public void Dispose()
        {
            driver.Close();
            driver.Dispose();
        }
    }
    public class PoeWiki : WebFactory
    {
        public List<string> OpenwebAndGetElementsToFile(string URL)
        {
            List<string> ItemsList  = OpenwebAndGetElementsToFile(URL, "table[class*='wikitable sortable item-table jquery-tablesorter']", "span[class*='c-item-hoverbox']");
            return ItemsList;
        }
    }
    public class PoeNinja : WebFactory
    {
        public List<string> OpenwebAndGetElementsToFile(string URL)
        {
            return OpenwebAndGetElementsToFile(URL, "div[class*='filter-container']", "div[class*='filter-list-cell']");
        }
    }
}
