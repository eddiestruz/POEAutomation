//namespace SeleniumProj
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Windows.Forms;

namespace SeleniumProj
{
    public class PoeTradePage
    {
        public decimal ExRate;
        IWebDriver driver;

        //public ItemStatisticData itemStatistic = new ItemStatisticData();

        public PoeTradePage(string URL, decimal ExRate)
        {
            driver = SeleniumProj.Web3Functions.OpenBrowser(URL);
            this.ExRate = ExRate;
        }

        public void Navigate(string URL)
        {
            driver.Navigate().GoToUrl(URL);
        }
        public void SearchItem(string ItemName)
        {
            Thread.Sleep(1000);
            IWebElement nameElement = driver.FindElement(By.Id("name"));
            nameElement.SendKeys(ItemName);
            nameElement.SendKeys(OpenQA.Selenium.Keys.Return);
            Thread.Sleep(1000);
        }
        public ItemStatisticData CalcAveragePriceAndSetTime()
        {
            ItemStatisticData itemStats = new ItemStatisticData();
            GetAveragePrice(itemStats);
            GetItemSetTimes(itemStats);
            return itemStats;
        }

        public void GetAveragePrice(ItemStatisticData itemStatistic)
        {
            int TotalCount = 0;
            decimal TotalPrice = 0;

            itemStatistic.FinalAvPRice20 = 0;
            itemStatistic.FinalAvPRice10 = 0;
            itemStatistic.FinalAvPRice50 = 0;

            bool isdone = false;
            int i = 0;

            while (isdone != true)
            {
                decimal PriceInC = GetPriceFromSeller(driver, i);
                if (PriceInC != -1)
                {
                    TotalPrice += PriceInC;
                    TotalCount++;
                    if (TotalCount == 10)
                        itemStatistic.FinalAvPRice10 = TotalPrice / TotalCount;
                    if (TotalCount == 20)
                        itemStatistic.FinalAvPRice20 = TotalPrice / TotalCount;
                }
                i++;
                if (i > 50)
                {
                    isdone = true;
                }
            }
            TotalCount = TotalCount != 0 ? TotalCount : 1;
            if (TotalCount >= 50)
                itemStatistic.FinalAvPRice50 = TotalPrice / TotalCount;
            
          
           //object[] TotalPagePrices = new object[] { itemStatistic.FinalAvPRice10, itemStatistic.FinalAvPRice20, itemStatistic.FinalAvPRice50, TotalCount };
            //string FinalResult = "Average Price First 10 = " + TotalPagePrices[0] + "\nAverage Price First 20 = " + TotalPagePrices[1] + "\nAverage Price Total(" + TotalPagePrices[3] + ") = " + TotalPagePrices[2];
            //return FinalResult;
        }
        public decimal GetPriceFromSeller(IWebDriver Driver, int index)
        {
            decimal TruePrice = -1;
            try
            {
                //item-container-1 item-container-6
                IWebElement ItemDetails = Driver.FindElement(By.CssSelector("tbody[id*='item-container-" + index + ""));
                IWebElement ItemPrice = ItemDetails.FindElement(By.CssSelector("span[data-name*='price_in_chaos_new']"));
                IWebElement ItemCurency = ItemDetails.FindElement(By.CssSelector("span[class*='has-tip currency']"));

                // IGN: ItemSeller
                string Price = ItemPrice.Text.Replace("×", "");
                string Currency = ItemCurency.GetAttribute("class");
                Currency = Currency.Replace("has-tip currency currency-", "");

                decimal ConvertedPrice = decimal.Parse(Price);
                if (Currency == "chaos")
                    TruePrice = ConvertedPrice;
                else if (Currency == "exalted")
                    TruePrice = ConvertedPrice * ExRate;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return TruePrice;
        }

        public void GetItemSetTimes(ItemStatisticData itemStatistic)
        {
            itemStatistic.AvTimeInMinutes10 = 0;
            itemStatistic.AvTimeInMinutes20 = 0;
            itemStatistic.AvTimeInMinutes50 = 0;

            decimal TotalTimeInMin = 0;
            try
            {
                var items = driver.FindElements(By.CssSelector("span[class*='found-time-ago']"));
                for (int i = 0; i < items.Count; i++)
                {
                    int timeInMin = gettime(items[i].Text);
                    TotalTimeInMin += timeInMin;

                    if (i == 10)
                    {
                        itemStatistic.AvTimeInMinutes10 = TotalTimeInMin / 10;
                        itemStatistic.AvTimeInMinutes10 = Decimal.Round(itemStatistic.AvTimeInMinutes10, 2);
                    }
                    if (i == 20)
                    {
                        itemStatistic.AvTimeInMinutes20 = TotalTimeInMin / 20;
                        itemStatistic.AvTimeInMinutes20 = Decimal.Round(itemStatistic.AvTimeInMinutes20, 2);
                    }
                }
                itemStatistic.AvTimeInMinutes50 = TotalTimeInMin / items.Count;
                itemStatistic.AvTimeInMinutes50 = Decimal.Round(itemStatistic.AvTimeInMinutes50, 2);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            //return itemStatistic.AvTimeInMinutes50;
        }
        private int gettime(string timeline)
        {
            int result = 0;
            bool isfound = false;
            if (timeline.Contains("seconds ago"))
            {
                int.TryParse(timeline.Replace(" seconds ago", ""), out result);
                result = result / 60;
                isfound = true;
            }
            if (timeline.Contains("minutes ago"))
            {
                int.TryParse(timeline.Replace(" minutes ago", ""), out result);
                isfound = true;
            }
            if (timeline.Contains("an hour ago"))
            {
                result = 60;
                isfound = true;
            }
            if (timeline.Contains(" hours ago"))
            {
                int.TryParse(timeline.Replace(" hours ago", ""), out result);
                result = result * 60;
                isfound = true;
            }
            if (timeline.Contains("Yesterday"))
            {
                result = 1 * 60 * 24;
                isfound = true;
            }
            if (timeline.Contains("days ago"))
            {
                int.TryParse(timeline.Replace(" days ago", ""), out result);
                result = result * 60 * 24;
                isfound = true;
            }

            if (timeline.Contains("week ago"))
            {
                int.TryParse(timeline.Replace(" week ago", ""), out result);
                result = result * 60 * 24 * 7;
                isfound = true;
            }

            if (timeline.Contains("weeks ago"))
            {
                int.TryParse(timeline.Replace(" weeks ago", ""), out result);
                result = result * 60 * 24 * 7;
                isfound = true;
            }
            if (timeline.Contains("month ago"))
            {
                int.TryParse(timeline.Replace(" month ago", ""), out result);
                result = result * 60 * 24 * 7 *4;
                isfound = true;
            }
            if (timeline.Contains("months ago"))
            {
                int.TryParse(timeline.Replace(" months ago", ""), out result);
                result = result * 60 * 24 * 7 * 4;
                isfound = true;
            }
            if (!isfound )
            {
                Console.WriteLine("result didnt found");
            }
            return result;
        }
    }
}
