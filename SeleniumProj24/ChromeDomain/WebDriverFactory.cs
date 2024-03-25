using LogProject;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumProj.ChromeDomain.ChromeFiles;
using SeleniumProj.Config;
using System;
using System.Diagnostics;
using System.Threading;

namespace SeleniumProj.ChromeDomain
{
    public class WebDriverFactory
    {
        public IWebDriver m_WebDriver;
        public int m_DriversCounter;
        private string m_ChromUserData;
        public string m_ChromAppData;
        public string m_ProjDataPath;
        public string m_ProfileName;

        private ChromeOptions m_ChromeOptions;
        private bool m_UseDebugMode;
        private bool m_UseCache;
        ILogger m_Logger;
        private static readonly Object locker = new Object();

        public WebDriverFactory(string chromUserData, string chromAppData, string projDataPath, ChromeOptions chromeOptions, ILogger logger, bool useDebugMode = false, bool useCache = false)
        {
            m_DriversCounter = 0;
            m_ChromUserData = chromUserData;
            m_ChromAppData = chromAppData;
            m_ProjDataPath = projDataPath;
            m_ChromeOptions = chromeOptions;
            m_UseDebugMode = useDebugMode;
            m_UseCache = useCache;
            m_Logger = logger;

            m_ProfileName =  "Profile 1";  //"Default";
        }

        public IWebDriver CreateWebDriver(int driverIndex)
        {
            lock (locker)
            {
                m_DriversCounter = driverIndex;

                if (m_DriversCounter == 1)
                    return CreateCacheAndMainWebDriver(m_ChromeOptions);

                return CloneNewWebDriver(m_ChromeOptions);
            }
        }

        private void PutUpdatedCacheToCoreFolder(string fromPath, string rootPath, string profileName)
        {
            var chromeCacheFilesCreator = new ChromeCacheFilesCreator(fromPath, rootPath, $@"{rootPath}\{profileName}");
            chromeCacheFilesCreator.CopyRelevantCache();
        }

        private IWebDriver CloneNewWebDriver(ChromeOptions chromeOptions)
        {
            m_WebDriver = CreateCloneOfWebDriver(chromeOptions);
            Thread.Sleep(1000);

            return m_WebDriver;
        }

        private IWebDriver CreateCloneOfWebDriver(ChromeOptions chromeOptions)
        {
            Tools.CopyFilesFromFolderToFolder($@"{m_ProjDataPath}\Driver1", $@"{m_ProjDataPath}\Driver{m_DriversCounter}");

            chromeOptions.AddArguments(@"user-data-dir=" + m_ProjDataPath + @"\Driver" + m_DriversCounter);
            chromeOptions.AddArgument($"profile-directory={m_ProfileName}");

            //m_WebDriver = new ChromeDriver(MainTest.ChromDrivePath, chromeOptions);
            m_WebDriver = new ChromeDriver(chromeOptions);
            MainTest.Params.driver = m_WebDriver;

            var js = (IJavaScriptExecutor)m_WebDriver;
            js.ExecuteScript("document.body.style.zoom='100%'");

            return m_WebDriver;
        }

        private IWebDriver CreateCacheAndMainWebDriver(ChromeOptions chromeOptions)
        {
            int retries = 0;
            bool isOk = false;
            while (isOk != true && retries < 2)
            {
                try
                {
                    //m_ProjDataPath = C:\Users\Eddie\AppData\Local\Google\Chrome\User Data\PoeSearchProj
                    //m_ProfileName = Profile 1 
                    chromeOptions.AddArgument("no-sandbox");
                    chromeOptions.AddArguments($@"user-data-dir={m_ProjDataPath}\Driver1");
                    chromeOptions.AddArgument($"profile-directory={m_ProfileName}");

                    if (m_UseCache)
                        PutUpdatedCacheToCoreFolder($@"{m_ChromUserData}\{m_ProfileName}"
                            , $@"{m_ProjDataPath}\Driver1", m_ProfileName);

                    if (m_UseDebugMode)
                        ApplyDebugModeToChromeDriver(chromeOptions);

                    //m_WebDriver = new ChromeDriver(MainTest.ChromDrivePath, chromeOptions);
                    m_WebDriver = new ChromeDriver(chromeOptions);
                    m_WebDriver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(67);
                    MainTest.Params.driver = m_WebDriver;

                    //var js = (IJavaScriptExecutor)m_WebDriver;
                    //js.ExecuteScript("document.body.style.zoom='100%'");

                    isOk = true;
                }
                catch (OpenQA.Selenium.WebDriverException ex)
                {
                    m_Logger.Warning($"Driver failed to Load : {ex.Message}");
                    m_DriversCounter++;
                    retries++;
                }
            }

            return m_WebDriver;
        }

        private void ApplyDebugModeToChromeDriver(ChromeOptions chromeOptions)
        {
            chromeOptions.DebuggerAddress = "127.0.0.1:9222";

            ////To debug existing chrome. close all and reOpen it using the code below. see testAuto.csproj
            ////simple words: close all chrome instances- run this code: , then rerun wante selenium.csproj

            var chromeInstances = Process.GetProcessesByName("chrome");
            foreach (var p in chromeInstances)
                p.Kill();

            var process = new Process();
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.FileName = $@"C:\Program Files\Google\Chrome\Application\chrome.exe";
            process.StartInfo.Arguments = $"--remote-debugging-port=9222 -- \"%1\"";
            process.Start();


        }
    }
}
