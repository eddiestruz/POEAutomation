using LogProject;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using SeleniumProj.ChromeDomain;

namespace YoutubeProj
{
    public class YoutubeWeb : ChromeWebBase
    {
        public YoutubeWeb(ILogger logger) : base(logger, null, false, true, false, true)
        {
            //OpenSession();

            m_Logger = logger;
        }

        public void OpenURLAndAddToList()
        {
            string url = @"https://music.youtube.com/watch?v=5M65q33b6hc";

            WebDriver.Url = url;

            var allSongsElements = WebDriver.FindElements(By.CssSelector("ytmusic-player-queue-item[class*='style-scope ytmusic-player-queue']"));


            foreach (var songElement in allSongsElements)
            {
                var song = songElement.FindElement(By.CssSelector("div[class*='player-queue-item']"));

                var a = song.FindElement(By.CssSelector("yt-icon[class*='ytmusic-play-button'"));
                var str = a.GetAttribute("innerHTML");

                var executor = (IJavaScriptExecutor)WebDriver;
                executor.ExecuteScript("arguments[0].scrollIntoView(true);", a);

                Actions actions = new Actions(WebDriver);

                actions.MoveToElement(a).Build().Perform();


                actions.ContextClick(a).Perform();

            }
        }

        public void OpenURLAndSubscribe()
        {
            string url = @"https://www.youtube.com/@ayalabarak147";

            var driver = new ChromeDriver();

            driver.Url = url;

            //yt-button-shape id="subscribe-button-shape"

            var allSongsElement = driver.FindElement(By.CssSelector("yt-button-shape[id*='subscribe-button-shape']"));
            allSongsElement.Click();

            //Actions actions = new Actions(WebDriver);
            //actions.MoveToElement(a).Build().Perform();
            //actions.ContextClick(a).Perform();

            Screenshot ss = ((ITakesScreenshot)WebDriver).GetScreenshot();
            ss.SaveAsFile(@"C:\Users\Eddie\Downloads\SeleniumTestingScreenshot.jpg");

        }
    }

}

