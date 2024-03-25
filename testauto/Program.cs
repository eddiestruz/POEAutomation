using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace testauto
{
    class Program
    {
        static void Main(string[] args)
        {
            string absoluteFilePath = $@"C:\Program Files\Google\Chrome\Application\chrome.exe"; //$@"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe";
            string arguments = $"--remote-debugging-port=9222 -- \"%1\"";

            System.Diagnostics.Process process = System.Diagnostics.Process.Start(absoluteFilePath, arguments);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.Start();

            //C:\Users\Eddie\AppData\Local\Google\Chrome\User Data\Default
            //string m_ProjDataPath = @"C:\Users\Eddie\AppData\Local\Google\Chrome\User Data\PoeSearchProj";
            //string m_ProfileName = @"Default";
            //m_ProfileName = Profile 1 
            //var chromeOptions = new ChromeOptions();
            //chromeOptions.AddArgument("no-sandbox");
            //chromeOptions.AddArguments($@"user-data-dir={m_ProjDataPath}\Driver1");
            //chromeOptions.AddArgument($"profile-directory={m_ProfileName}");
            //chromeOptions.DebuggerAddress = "127.0.0.1:9222";
            //string chromeDriverPath = @"C:\Users\Eddie\Documents\Visual Studio 2015\Projects\POEAutomation\SeleniumProj\bin\Debug\Data\chromedriver.exe";
            //IWebDriver driver = new ChromeDriver(chromeDriverPath, chromeOptions);
            //driver.Url = "https://www.google.co.il/";

        }
    }
}
