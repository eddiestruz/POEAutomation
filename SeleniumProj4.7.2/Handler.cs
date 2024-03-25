using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class Handler
    {
        public static void WaitForTextToAppear(IWebDriver Driver, string CSSSelectorValue, string waitingTextToAppear)
        {
            WaitForTextToAppear(Driver, CSSSelectorValue, waitingTextToAppear, 0, 0, 1);
        }

        public static void WaitForTextToAppear(IWebDriver Driver, string CSSSelectorValue, string waitingTextToAppear, int Hours, int Minutes, int Seconds)
        {
            var driverWait = new WebDriverWait(Driver, new TimeSpan(Hours, Minutes, Seconds));
            driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementWithText(By.CssSelector(CSSSelectorValue), waitingTextToAppear));
        }

        public static void WaitForElementToAppear(IWebDriver driver, string CSSSelectorValue)
        {
            var driverWait = new WebDriverWait(driver, new TimeSpan(0, 0, 5));
            driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.VisibilityOfAllElementsLocatedBy(By.CssSelector(CSSSelectorValue)));
        }
    }
}
