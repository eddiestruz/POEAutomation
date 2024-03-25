using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using System.Threading;
using OpenQA.Selenium.Chrome;
using SeleniumProj;

namespace SeleniumProj.POENinja
{
    public class MostUsedItems
    {
        public List<string> UsedItems = new List<string>();
        //IWebDriver driver = new ChromeDriver(MainTest.ChromDrivePath);
        IWebDriver driver = new ChromeDriver();

        public void GetMostUsedItemst()
        {
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(27);


            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_shields");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_claws");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_daggers");
            
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_wands");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_flasks");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_gloves");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_helmets");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_jewels");
            //AddItemsFromURL("https://pathofexile.gamepedia.com/List_of_unique_boots");
        }

        private void AddItemsFromURL(string URL)
        {
            int countries = 0;
            bool isok = false;
            while (!isok && countries < 5)
            {
                try
                {
                    driver.Navigate().GoToUrl(URL);
                    isok = true;
                }
                catch (Exception)
                {
                    countries++;
                    driver = new ChromeDriver();
                    //driver = new ChromeDriver(MainTest.ChromDrivePath);
                }
            }

            var Elements = driver.FindElements(By.CssSelector("span[class*='c-item-hoverbox__activator']"));
            foreach (var item in Elements)
                UsedItems.Add(item.Text);
        }
    }
}

