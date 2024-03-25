using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class PoeTradePageBuilder
    {
        //Synthesis
        string baseUrl = @"http://poe.trade/search";
        IWebDriver driver;
        public PoeTradePageBuilder(string url)
        {
            baseUrl = url;
            driver = Web3Functions.OpenBrowser(url);
        }
        public void SetMods()
        {
            List<string> modsList = new List<string>();
            modsList.Add("to maximum life");
            SetSearchCondition(2);
            foreach (var mod in modsList)
                AddMode(mod);
        }
        private void SelectLeague(string leagueName)
        {
            Web3Functions.ActivateObject(driver, 5.ToString(), "cssselector", "select[name*='league']", "select", leagueName, "");
        }
        private void AddMode(string modName)
        {
            List<IWebElement> elements = driver.FindElements(By.CssSelector("div[class*='row explicit']")).ToList();
            IWebElement element = elements[elements.Count - 2].FindElement(By.CssSelector("div[class*='large-12 column']"));
            element.FindElement(By.CssSelector("a[class*='chosen-single']")).Click();
            Thread.Sleep(100);
            element.FindElement(By.CssSelector("input[type*='text']")).SendKeys(modName);
            Thread.Sleep(100);
            Web3Functions.ActivateObject(driver, "li[class*='active-result']", "click", "");
            Web3Functions.ActivateObject(driver, "cssselector~cssselector", "div[id='explicit-groups']~a[class*='right secondary']", "click", "");
        }
        public void SetSearchCondition(int countMods)
        {
            List<IWebElement> elements = driver.FindElements(By.CssSelector("div[class*='row explicit']")).ToList();
            IWebElement element = elements[elements.Count - 1].FindElement(By.CssSelector("div[class*='large-12 column']"));
            element.FindElement(By.CssSelector("a[class*='chosen-single']")).Click();
            Thread.Sleep(100);
            element.FindElement(By.CssSelector("input[type*='text']")).SendKeys("Count");
            Thread.Sleep(100);
            element.FindElement(By.CssSelector("li[class*='active-result']")).Click();
            element.FindElement(By.CssSelector("input[name*='group_min']")).SendKeys(countMods.ToString());
        }
    }
}
