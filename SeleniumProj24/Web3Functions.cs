using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Chrome;
using System.Threading;
using System.Data.OleDb;
using OpenQA.Selenium.IE;
using System.Drawing;
//using System.Windows.Forms;
using System.Text.RegularExpressions;
using OpenQA.Selenium.Remote;
using System.Reflection;
using SeleniumProj.Config;

namespace SeleniumProj
{
    public class Web3Functions
    {
        public static string ChromDrivePath = System.IO.Directory.GetCurrentDirectory() + @"\Data";
        public static ChromeOptions options = new ChromeOptions();
        //static string ChromUserDataPath = @"C:\Users\Eddie\AppData\Local\Google\Chrome\User Data\PoeSearchProj";

        static Object locker = new Object();
        //static int CountBrowsers = 1;

        public Web3Functions()
        {
        }


        public static IWebDriver CreateDriverAndGoToURL(string URL)
        {
            IWebDriver Driver;

            ChromeOptions options = new ChromeOptions();
            //Driver = new ChromeDriver(ChromDrivePath, options);
            Driver = new ChromeDriver(options);
            Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(67);

            bool IsBrowserLoaded = false;
            while (IsBrowserLoaded != true)
            {
                try
                {
                    Driver.Url = URL;
                    IsBrowserLoaded = true;
                }
                catch (Exception)
                {
                    Console.WriteLine("Failed to load URL, will refresh");
                    try
                    {
                        Driver.Url = @"https://www.google.com";
                        Console.WriteLine("Google loaded, will retry again in a few seconds");
                        Thread.Sleep(5000);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Failed to load Google, will abort");
                        Thread.Sleep(5000);
                    }
                }
            }
            return Driver;
        }

        public static IWebDriver RefreshBrowser(IWebDriver Driver)
        {
            bool isrefreshok = false;
            int refreshcounter = 0;

            while (isrefreshok != true)
            {
                try
                {
                    Driver.Navigate().Refresh();
                    isrefreshok = true;
                }
                catch (Exception)
                {
                    if (refreshcounter > 10)
                    {
                        throw new Exception("Tried to Refresh 10 times, No Success");
                    }
                    refreshcounter++;
                }
            }
            return Driver;
        }

        public static IWebDriver OpenBrowser()
        {
            IWebDriver driver = new ChromeDriver();
            //IWebDriver driver = new ChromeDriver(MainTest.ChromDrivePath);

            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(27);
            return driver;
        }

        public static IWebDriver OpenBrowser(string logInURL)
        {
            return OpenBrowser(logInURL, "");
        }

        public static IWebDriver OpenBrowser(string logInURL, string IeOrFireFox)
        {
            IeOrFireFox = IeOrFireFox.ToLower();

            MainTest.Params.CreateBrowser(IeOrFireFox);
            MainTest.Params.driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(27);
            int tries = 0;
            try
            {
                MainTest.Params.driver.Url = logInURL;
            }
            catch (Exception)
            {
                tries++;
                MainTest.Params.driver.Navigate().Refresh();
                if (tries > 10)
                    throw new Exception("failed at load page after 10 tries");
            }
            return MainTest.Params.driver;
        }

        public static IWebDriver OpenBrowserMinimized(string logInURL, string IeOrFireFox)
        {
            IeOrFireFox = IeOrFireFox.ToLower();

            MainTest.Params.CreateBrowser(IeOrFireFox);
            MainTest.Params.driver.Manage().Window.Position = new Point(-2000, 0);
            MainTest.Params.driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(27);

            int tries = 0;
            try
            {
                MainTest.Params.driver.Url = logInURL;
            }
            catch (Exception)
            {
                tries++;
                MainTest.Params.driver.Navigate().Refresh();
                if (tries > 10)
                    throw new Exception("failed at load page after 10 tries");
            }

            return MainTest.Params.driver;
        }

        public static IWebDriver OpenBrowserLongWait(string logInURL, int WaitForBrowser)
        {
            MainTest.Params.CreateBrowser("chrome");
            MainTest.Params.driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(WaitForBrowser);
            int tries = 0;

            try
            {
                MainTest.Params.driver.Url = logInURL;
            }
            catch (Exception)
            {
                tries++;
                MainTest.Params.driver.Navigate().Refresh();
                if (tries > 10)
                    throw new Exception("failed at load page after 10 tries");
            }

            return MainTest.Params.driver;
        }

        public static IWebDriver ChangeBrowserTimeout(IWebDriver driver, int WaitForBrowser)
        {
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(WaitForBrowser);
            return driver;
        }

        public static IWebDriver Navigate(string logInURL)
        {
            int tries = 0;
            try
            {
                MainTest.Params.driver.Navigate().GoToUrl(logInURL);
            }
            catch (Exception)
            {
                tries++;
                if (tries > 10)
                    throw new Exception("failed at load page after 10 tries");
            }
            return MainTest.Params.driver;
        }

        public static void Navigate(ref IWebDriver driver, string logInURL)
        {
            int tries = 0;
            try
            {
                driver.Navigate().GoToUrl(logInURL);
            }
            catch (Exception)
            {
                tries++;
                if (tries > 10)
                    throw new Exception("failed at load page after 10 tries");
            }
        }

        public static void AddDefaultuserToChromeOptions()
        {
            TestGlobalParams.AddDefaultuserToChromeOptions();
        }

        public static void CloseBrowser(string CreationTime)
        {
            try
            {
                MainTest.Params.driver.Close();
            }
            catch (Exception)
            {
            }

            MainTest.Params.driver.Dispose();
        }

        public static object ActivateObject(IWebDriver driver, string SelectorValue, string Action, string Value)
        {
            return Web3Functions.ActivateObject(driver, "cssselector", SelectorValue, Action, Value);
        }

        public static object ActivateObject(IWebDriver driver, string SelectorType, string SelectorValue, string Action, string Value)
        {
            return Web3Functions.ActivateObject(driver, "5", SelectorType, SelectorValue, Action, Value, "");
        }

        public static object ActivateObject(IWebDriver driver, string TimeOutWait, string SelectorType, string SelectorValue, string Action, string Value, string SnapshotPath)
        {
            object Result = "";
            SelectorType = SelectorType.ToLower();
            string[] TheType = SelectorType.Split('~');
            string[] TheValue = SelectorValue.Split('~');
            SelectorType = SelectorType.ToLower();
            IWebElement Element;

            //IWebElement Element = driver.FindElement(By.XPath("html/body"));
            //IWebElement Element = driver.FindElement(By.TagName("body"));
            //IWebElement FullElement = Element;
            double TimeOut;
            bool IsValidTimout = double.TryParse(TimeOutWait, out TimeOut);
            if (IsValidTimout == false)
            {
                TimeOut = 0;
            }

            double TimeWaited = 0;
            DateTime StartTime = DateTime.Now;
            bool IsElementFoundOrTimeDone = false;
            while (IsElementFoundOrTimeDone != true)
            {
                try
                {
                    Element = GetElement(driver, TheType, TheValue);
                    Result = MakeAction(Element, Action, Value);
                    IsElementFoundOrTimeDone = true;
                    return Result;
                }
                catch (Exception)
                {
                    DateTime CurrentTime = DateTime.Now;
                    TimeWaited = (CurrentTime - StartTime).TotalMilliseconds / 1000;
                    if (TimeWaited > TimeOut)
                    {
                        IsElementFoundOrTimeDone = true;
                        //throw e;
                    }
                    else
                        Sync("1");
                }
                finally
                {
                    if (SnapshotPath != "")
                    {
                        int NameStartPos = SnapshotPath.LastIndexOf("\\");
                        string ImageName = SnapshotPath.Substring(NameStartPos + 1);
                        string thePath = SnapshotPath.Substring(0, NameStartPos + 1);
                        Tools.Snapshot(thePath, ImageName + ".jpg");
                    }
                }
            }

            return Result;
        }

        public static void Sync(string Time)
        {
            int TheTime;
            bool IsTimeFormatOk = int.TryParse(Time, out TheTime);
            System.Threading.Thread.Sleep(TheTime * 1000);
        }

        public static void GetCurrentTimeAndDateToExtTable(string ExtTableFieldName)
        {
            string CurrentTimeDate = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");

            SetToExtTable(ExtTableFieldName, CurrentTimeDate);
        }

        public static void SetToExtTable(string ExtTableField, string ValueToSet)
        {
            using (OleDbConnection connection = new OleDbConnection(MainTest.Params.connString))
            {
                connection.Open();
                OleDbCommand command = new OleDbCommand("UPDATE ExtTest" + MainTest.Params.TestNum + " SET " + ExtTableField + " = '" + ValueToSet + "' WHERE Index=" + MainTest.Params.CurrentIterationIndex, connection);
                command.ExecuteScalar();
            }
        }

        public static IWebElement FindInElement(IWebElement element, string Trace)
        {
            string[] Tag = Trace.Split('[');
            string SearchFor = Tag[1].Substring(0, Tag[1].Length - 1);
            var Elements = element.FindElements(By.CssSelector(Tag[0]));
            foreach (var ElementSon in Elements)
                if (ElementSon.GetAttribute("innerHTML").IndexOf(SearchFor) != -1)
                    return ElementSon;
            return element;
        }
        public static IWebElement FindOutElement(IWebElement element, string Trace)
        {
            string[] Tag = Trace.Split('[');
            string SearchFor = Tag[1].Substring(0, Tag[1].Length - 1);
            var Elements = element.FindElements(By.CssSelector(Tag[0]));
            foreach (var ElementSon in Elements)
                if (ElementSon.GetAttribute("outerHTML").IndexOf(SearchFor) != -1)
                    return ElementSon;
            return element;
        }
        public static IWebElement GetElement(IWebDriver driver, string[] TheType, string[] TheValue)
        {
            IWebElement Element = GetEelementFromDriverByType(driver, TheType[0], TheValue[0]);
            for (int i = 1; i < TheType.Length; i++)
            {
                Element = GetEelementByType(Element, TheType[i], TheValue[i]);
            }
            return Element;
        }

        private static IWebElement GetEelementByType(IWebElement Element, string TheType, string TheValue)
        {
            switch (TheType)
            {
                case "id":
                    Element = Element.FindElement(By.Id(TheValue));
                    break;
                case "name":
                    Element = Element.FindElement(By.Name(TheValue));
                    break;
                case "class":
                    Element = Element.FindElement(By.ClassName(TheValue));
                    break;
                case "cssselector":
                    Element = Element.FindElement(By.CssSelector(TheValue));
                    break;
                case "findinelement":
                    Element = FindInElement(Element, TheValue);
                    break;
                case "findoutelement":
                    Element = FindOutElement(Element, TheValue);
                    break;

                default:
                    throw new Exception("ActivateObject Identify methode " + TheType + " Wasn't Found=");
            }

            return Element;
        }
        private static IWebElement GetEelementFromDriverByType(IWebDriver driver, string TheType, string TheValue)
        {
            IWebElement Element;
            switch (TheType)
            {
                case "id":
                    Element = driver.FindElement(By.Id(TheValue));
                    break;
                case "name":
                    Element = driver.FindElement(By.Name(TheValue));
                    break;
                case "class":
                    Element = driver.FindElement(By.ClassName(TheValue));
                    break;
                case "cssselector":
                    Element = driver.FindElement(By.CssSelector(TheValue));
                    break;
                case "findinelement":
                    Element = driver.FindElement(By.TagName("body"));
                    Element = FindInElement(Element, TheValue);
                    break;
                case "findoutelement":
                    Element = driver.FindElement(By.TagName("body"));
                    Element = FindOutElement(Element, TheValue);
                    break;

                default:
                    throw new Exception("ActivateObject Identify methode " + TheType + " Wasn't Found=");
            }

            return Element;
        }

        public static object MakeAction(IWebElement Element, string Action, string Value)
        {
            object Result = "";
            //**Make the Action, like Click or set
            Action = Action.ToLower();
            switch (Action)
            {
                case "isstringexist":
                    if (Element.Text.IndexOf(Value) == -1)
                        throw new Exception("ActivateObject :Expected string not Appears on the Element in Case " + iActivateObject.OrgSelectorType + " Element info: " + Element.ToString());
                    break;
                case "isstringnotexist":
                    if (Element.Text.IndexOf(Value) != -1)
                        throw new Exception("ActivateObject :Expected string not Appears on the Element in Case " + iActivateObject.OrgSelectorType + " Element info: " + Element.ToString());
                    break;
                case "gettexttoexttable":
                    string InnerText = Element.Text;
                    SetToExtTable(Value, InnerText);
                    break;
                case "click":
                    Element.Click();
                    break;
                case "getelement":
                    return Element;
                case "getelements":
                    string[] Tag = Value.Split('[');
                    string SearchFor = Tag[1].Substring(0, Tag[1].Length - 1);
                    var Elements = Element.FindElements(By.CssSelector(Tag[0]));
                    return Elements;
                case "getpropertylistfromelements":
                    string[] TheValue = Value.Split('~');
                    var Elementslist = Element.FindElements(By.CssSelector(TheValue[0]));
                    List<string> AttributeList = new List<string>();
                    foreach (var item in Elementslist)
                        AttributeList.Add(item.GetAttribute(TheValue[1]));
                    Result = AttributeList;
                    break;
                case "set":
                    Element.SendKeys(Value);
                    break;
                case "select":
                    Element.Click();
                    IWebElement myelement = Element.FindElements(By.TagName("option")).Where(elem => elem.Text.Trim() == Value).FirstOrDefault();
                    myelement.Click();
                    break;
                case "displayed":
                    if (Element.Displayed == false)
                        throw new Exception("Element Not Exist Wasn't Found=");
                    break;
                case "returtext":
                    Result = Element.Text;
                    break;
                case "returattribute":
                    Result = Element.GetAttribute(Value);
                    break;
                default:
                    Console.WriteLine("Activate Object IdValue -Does not Exist");
                    break;
            }
            return Result;
        }
    }

}