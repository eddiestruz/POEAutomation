using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.IE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumProj.Config
{
    public class TestGlobalParams
    {
        [DllImport("kernel32.dll")]
        public static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        public bool IsStartAppAsked;
        public bool IsAccessOpenRequired;
        public string TestNum;
        public string TestName;
        public IWebDriver driver;
        public string defaultdriver = "chrome";
        public bool IsTestPassed;
        public string CurrentIterationIndex;
        public string ExceptionDetails = "No Details";
        public string connString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\\netapp-il-cifs\automation\AutomationProject\DataBase\";

        static ChromeOptions chromeOptions = new ChromeOptions();
        public Web3Functions FunctionInvoker = new Web3Functions();
        public MainTestGlconfigurations Configuration = new MainTestGlconfigurations();

        public TestGlobalParams(string NumTest, string Browser, string DBName)
        {
            Browser = Browser.ToLower();
            TestNum = NumTest;
            IsTestPassed = true;
            connString = connString + DBName;
            IsStartAppAsked = false;
            IsAccessOpenRequired = false;
        }

        //public void ThrowException(string ExceptionDetails)
        //{
        //    MainTest.Params.ExceptionDetails = ExceptionDetails;
        //    AcessFunctions.UpdateDB("Test_WEB3", "TestID", MainTest.Params.TestNum, "TestID", MainTest.Params.TestNum, "ExceptionMessage", MainTest.Params.ExceptionDetails);
        //}

        public static void AddDefaultuserToChromeOptions()
        {
            chromeOptions.AddArguments(@"user-data-dir=/Users/Eddie/AppData/Local/Google/Chrome/User Data/Default");
        }

        public void CreateBrowser(string Driver)
        {
            if (Driver == "")
                Driver = MainTest.Params.defaultdriver;

            switch (Driver)
            {
                case "chrome":
                    //MainTest.Params.driver = new ChromeDriver(MainTest.ChromDrivePath, chromeOptions);
                    MainTest.Params.driver = new ChromeDriver(chromeOptions);
                    break;
                case "ie":
                    var options = new InternetExplorerOptions();
                    options.IntroduceInstabilityByIgnoringProtectedModeSettings = true;
                    options.RequireWindowFocus = true;
                    MainTest.Params.driver = new InternetExplorerDriver(@"\\netapp-il-cifs\automation\AutomationProject\", options);
                    break;
                case "mozilla":
                    MainTest.Params.driver = new FirefoxDriver();
                    break;
                default:
                    MainTest.Params.driver = new ChromeDriver();
                    break;
            }
        }

        public TestGlobalParams(string NumTest, string Browser, string _defaultbrowser, string DBName)
        {
            Browser = Browser.ToLower();
            TestNum = NumTest;
            IsTestPassed = true;
            defaultdriver = _defaultbrowser;
            connString = connString + DBName;
        }
    }
}
