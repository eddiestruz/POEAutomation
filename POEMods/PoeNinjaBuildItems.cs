using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumProj;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POEMods
{
    public class PoeNinjaBuildItems
    {
        public static IWebDriver driver = Web3Functions.OpenBrowser();

        public static List<string> GetCharUrlsFromUrl(string globalUrl)
        {
            driver.Navigate().GoToUrl(globalUrl);
            Thread.Sleep(3000);

            //IWebElement Results = driver.FindElement(By.CssSelector("div[class*='result-box']"));
            var CharsElements = driver.FindElements(By.CssSelector("a[class*='block']"));

            List<string> CharUrls = new List<string>();
            foreach (var item in CharsElements)
            {
                CharUrls.Add(item.GetAttribute("href"));
            }
            return CharUrls;
        }
        public static List<ItemMods> getitemsfromCharpage(string logInURL)
        {
            List<ItemMods> items = new List<ItemMods>();

            bool isOk = false;
            int counter = 0;
            while (isOk != true)
            {
                try
                {
                    items = new List<ItemMods>();
                    Thread.Sleep(100);
                    MainTest.Params.driver = driver;
                    driver.Navigate().GoToUrl(logInURL);
                    Thread.Sleep(300);
                    foreach (GearCollection itemType in Enum.GetValues(typeof(GearCollection)))
                    {
                        if (itemType == GearCollection.MainHand)
                            try { items.Add(GetItem(GetItemsElement(driver, itemType))); } catch (Exception) { items.Add(new ItemMods()); }
                        else if (itemType == GearCollection.RingRight || itemType == GearCollection.RingLeft)
                            try { items.Add(GetItem(GetItemsElement(driver, itemType))); } catch (Exception) { items.Add(new ItemMods()); }
                        else
                            items.Add(GetItem(GetItemsElement(driver, itemType)));
                    }
                    isOk = true;
                }
                catch (Exception )
                {
                    counter++;
                    driver = Web3Functions.OpenBrowser();
                    driver.Navigate().GoToUrl(logInURL);

                    if (counter > 5)
                    {
                        Console.WriteLine("No Success");

                        isOk = true;
                    }
                }
            }

            return items;
        }

        private static ItemMods GetItem(IWebElement tooltipElement)
        {
            int ModsCount = tooltipElement.FindElements(By.CssSelector("div[class*='magic']")).Count;
            bool isCorrupted = 1 == tooltipElement.FindElements(By.CssSelector("div[class*='corrupted']")).Count ? true : false;

            bool isunique = 1 == tooltipElement.FindElements(By.CssSelector("div[class*='unique']")).Count ? true : false;
            string[] itemDetails = tooltipElement.Text.Replace("\n", "").Split('\r');
            ItemMods item = new ItemMods(itemDetails.ToList().GetRange(itemDetails.Length - ModsCount - 1, ModsCount).ToArray());
            ItemMods.UpdatePrefixAndSufixes(ref item, ItemsSearch.ModsList);
            item.Details.Rarity = isunique ? "Unique" : "Rare";
            item.ItemName = itemDetails[0];
            item.GetItemType(itemDetails[1]);
            item = ItemMods.UpdatePrefixAndSufixes(ref item, POEMods.ItemsSearch.ModsList);
            return item;
        }

        private static IWebElement GetItemsElement(IWebDriver driver, GearCollection itemType)
        {

            string CssSelectorLocation = GetCssSelectorLocator(itemType);
            IWebElement bootsElement = driver.FindElement(By.CssSelector(CssSelectorLocation));
            Actions action = new Actions(driver);
            action.MoveToElement(bootsElement).Build().Perform();
            Thread.Sleep(100);
            Handler.WaitForElementToAppear(driver, "div[class*='tooltip']");
            IWebElement tooltipElement = driver.FindElement(By.CssSelector("div[class*='tooltip']"));
            return tooltipElement;
        }

        private static string GetCssSelectorLocator(GearCollection itemType)
        {
            switch (itemType)
            {
                case GearCollection.Hemlet:
                    return "div[style*='left: 151px; top: 0px']";
                case GearCollection.MainHand:
                    return "div[style*='left: 0px; top: 5px']";
                //case GearCollection.OffHand:
                //    return "div[style*='left: 302px; top: 5px']";
                case GearCollection.Body:
                    return "div[style*='left: 151px; top: 99px']";
                case GearCollection.Boots:
                    return "div[style*='left: 250px; top: 198px']";
                case GearCollection.Gloves:
                    return "div[style*='left: 52px; top: 198px']";
                case GearCollection.Belt:
                    return "div[style*='left: 151px; top: 245px;']";
                case GearCollection.Amulet:
                    return "div[style*='left: 250px; top: 94px']";
                case GearCollection.RingRight:
                    return "div[style*='left: 250px; top: 146px;']";
                case GearCollection.RingLeft:
                    return "div[style*='left: 99px; top: 146px;']";
                default:
                    break;
            }

            return "-1";
        }
    }
    public enum GearCollection : long
    {
        Hemlet,
        MainHand,
        //OffHand,
        Boots,
        Gloves,
        Belt,
        Body,
        Amulet,
        RingRight,
        RingLeft
    }

}
