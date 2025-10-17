using LogProject;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumProj.ChromeDomain
{
    public class ChromeWebBase
    {
        protected IWebDriver m_WebDriver;
        public ChromeOptions m_ChromeOptions;
        protected static WebDriverFactory m_WebDriverFactory;
        public int m_DriverIndexer = 1;

        protected string m_ChromUserData = @"C:\Users\Eddie\AppData\Local\Google\Chrome\User Data";
        protected string m_ChromAppData = @"C:\Users\Eddie\AppData\Local\Google\Chrome\User Data\FPProj\Driver1";
        protected string m_ProjDataPath = @"C:\Users\Eddie\Documents\Visual Studio 2015\Projects\FP18\FP18\bin\Debug\Data\Drivers\Copies";

        protected ILogger m_Logger;

        protected static readonly Object locker = new Object();

        protected IWebDriver WebDriver
        {
            get
            {
                if (m_WebDriver == null)
                {
                    lock (locker)
                    {
                        if (m_WebDriver == null)
                        {
                            CreateWebDriver();
                        }
                    }
                }
                return m_WebDriver;
            }
            set
            {
                m_WebDriver = value;
            }
        }

        public ChromeWebBase()
        {
        }
        
        public ChromeWebBase(ILogger logger, ChromeOptions chromeOptions = null, bool useDebugMode = false, bool useCache = false, bool useHeadLess = false, bool MaximizeWindow = false) : base()
        {
            m_Logger = logger;

            m_ChromeOptions = CreateChromeOptions(chromeOptions, useHeadLess, MaximizeWindow);

            m_WebDriverFactory = new WebDriverFactory(m_ChromUserData, m_ChromAppData, m_ProjDataPath, m_ChromeOptions, m_Logger, useDebugMode, useCache);
        }

        public ChromeWebBase(string chromUserData, string chromAppData, string projDataPath, ILogger logger, ChromeOptions chromeOptions = null, bool useDebugMode = false, bool useCache = false, bool useHeadLess = false, bool MaximizeWindow = false) : base()
        {
            m_Logger = logger;
            m_ChromUserData = chromUserData;
            m_ChromAppData = chromAppData;
            m_ProjDataPath = projDataPath;
            m_ChromeOptions = CreateChromeOptions(chromeOptions, useHeadLess, MaximizeWindow);

            m_WebDriverFactory = new WebDriverFactory(m_ChromUserData, m_ChromAppData, m_ProjDataPath, m_ChromeOptions, m_Logger, useDebugMode, useCache);
        }

        private ChromeOptions CreateChromeOptions(ChromeOptions chromeOptions, bool useHeadLess, bool MaximizeWindow)
        {
            m_ChromeOptions = chromeOptions ?? new ChromeOptions();

            if (useHeadLess)
                m_ChromeOptions.AddArgument("--headless");
            if (MaximizeWindow)
                m_ChromeOptions.AddArgument("--start-maximized");

            return m_ChromeOptions;
        }

        public void Close()
        {
            try
            {
                m_WebDriver.Close();
                m_WebDriver.Dispose();
            }
            catch (Exception ex)
            {
                m_Logger.Warning(ex.Message);
            }
        }

        public virtual void SwitchToTab(string windowName)
        {
            bool isWindowFound = false;
            foreach (var WindowHandle in WebDriver.WindowHandles)
            {
                string currentWindowName = WebDriver.SwitchTo().Window(WindowHandle).Title;

                if (currentWindowName.Contains(windowName))
                {
                    isWindowFound = true;
                    break;
                }
            }

            if (!isWindowFound)
                throw new Exception($"Error in SwitchToWhatsAppTab - Window name {windowName} was not found");
        }

        public virtual void OpenNewTab()
        {
            ((IJavaScriptExecutor)WebDriver).ExecuteScript("window.open()");

            bool isWindowFound = false;
            foreach (var WindowHandle in WebDriver.WindowHandles)
            {
                string currentWindowName = WebDriver.SwitchTo().Window(WindowHandle).Url;

                if (currentWindowName.Equals("about:blank"))
                {
                    isWindowFound = true;
                    break;
                }
            }

            if (!isWindowFound)
                throw new Exception($"Error in SwitchToWhatsAppTab - Window was not found");
        }

        public void CreateWebDriver()
        {
            m_WebDriverFactory.m_DriversCounter = 1;
            m_WebDriver = m_WebDriverFactory.CreateWebDriver(m_DriverIndexer);
            m_DriverIndexer++;
        }

        public void SetWebDriver(IWebDriver webDriver)
        {
            m_WebDriver = webDriver;
        }

        protected void FindElementAndSendKeys(string selectorText, string SendKeysText)
        {
            var userName = FindElementsWithWait(selectorText).ToList();
            userName[0].Clear();
            userName[0].SendKeys(SendKeysText);
        }

        protected IWebElement FindElementWithWait(string selectorText)
        {
            int counter = 0;
            bool isOk = false;
            while (!isOk && counter < 20)
            {
                try
                {
                    var userName = WebDriver.FindElement(By.CssSelector(selectorText));
                    return userName;
                }
                catch (Exception)
                {
                    Thread.Sleep(200);
                    counter++;
                }
            }

            throw new Exception("element not found");
        }

        protected IReadOnlyCollection<IWebElement> FindElementsWithWait(string selectorText)
        {
            int counter = 0;
            bool isOk = false;
            while (!isOk && counter < 20)
            {
                try
                {
                    var userNames = WebDriver.FindElements(By.CssSelector(selectorText));
                    if (userNames.Count > 0)
                        return userNames;
                    else
                    {
                        counter++;
                        Thread.Sleep(200);
                    }

                }
                catch (Exception)
                {
                    Thread.Sleep(200);
                    counter++;
                }
            }

            throw new Exception("element not found");
        }


        protected void FindElementAndClick(string selectorText)
        {
            var element = FindElementWithWait(selectorText);
            element.Click();
        }
    }
}
