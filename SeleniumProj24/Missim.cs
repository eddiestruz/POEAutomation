using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SeleniumProj
{
    public class Missim
    {
        IWebDriver driver;
        public List<Dictionary<string, float>> dictList = new List<Dictionary<string, float>>();
        int indecator = 0;
        public void openUrl(string url)
        {
            driver = Web3Functions.OpenBrowser();
            driver.Navigate().GoToUrl(url);
        }

        public void insetData(string stardDate, string endDate)
        {

            IWebElement city = driver.FindElement(By.Id("txtYeshuv"));
            city.SendKeys("כפר סבא");

            IWebElement nehes = driver.FindElement(By.Id("ContentUsersPage_DDLTypeNehes"));
            nehes.Click();
            Thread.Sleep(500);
            string Selector = "option";
            IWebElement myelement = nehes.FindElements(By.TagName(Selector)).Where(elem => elem.Text.Trim() == "דירת מגורים").FirstOrDefault();
            myelement.Click();
            Thread.Sleep(500);
            IWebElement iska = driver.FindElement(By.Id("ContentUsersPage_DDLMahutIska"));
            iska.Click();
            Thread.Sleep(500);
            Selector = "option";
            myelement = iska.FindElements(By.TagName(Selector)).Where(elem => elem.Text.Trim() == "דירה בבית קומות").FirstOrDefault();
            myelement.Click();

            IWebElement taarih = driver.FindElement(By.Id("ContentUsersPage_DDLDateType"));
            taarih.Click();
            Thread.Sleep(500);
            Selector = "option";
            myelement = taarih.FindElements(By.TagName(Selector)).Where(elem => elem.Text.Trim() == "מותאם אישית").FirstOrDefault();
            myelement.Click();

            ChooseDate("ctl00_ContentUsersPage_txtyomMechira_dateInput", stardDate);
            ChooseDate("ctl00_ContentUsersPage_txtadYomMechira_dateInput", endDate);

            Thread.Sleep(10000);
            IWebElement hipus = driver.FindElement(By.Id("ContentUsersPage_btnHipus"));
            hipus.Click();

        }




        private void ChooseDate(string id, string strDate)
        {

            IWebElement choosenDate = driver.FindElement(By.Id(id));
            choosenDate.SendKeys(strDate);
        }

        public Dictionary<string, float> takeData(int indecator, string elementID)
        {

            IWebElement dataRow = driver.FindElement(By.Id(elementID + indecator));
            dataRow.Click();

            IWebElement Price = driver.FindElement(By.Id("ContentUsersPage_lblMcirMozhar"));
            IWebElement Arnona = driver.FindElement(By.Id("ContentUsersPage_lblShetachBruto"));
            IWebElement Tabo = driver.FindElement(By.Id("ContentUsersPage_lblShetachNeto"));
            IWebElement Rooms = driver.FindElement(By.Id("ContentUsersPage_lblMisHadarim"));
            float price = float.Parse(Price.GetAttribute("innerHTML"));
            float arnona = float.Parse(Arnona.GetAttribute("innerHTML"));
            float tabo = float.Parse(Tabo.GetAttribute("innerHTML"));
            float rooms = float.Parse(Rooms.GetAttribute("innerHTML"));

            Dictionary<string, float> dict = new Dictionary<string, float>();
            dict.Add("price", price);
            dict.Add("arnona", arnona);
            dict.Add("tabo", tabo);
            dict.Add("rooms", rooms);

            return dict;
        }

        private bool CheckIfHalukaIsEqualToOne()
        {
            IWebElement tblElement = driver.FindElement(By.Id("ContentUsersPage_GridMultiD1"));
            var rows = tblElement.FindElements(By.CssSelector("tr"));
            var tdElements = rows[indecator+1].FindElements(By.CssSelector("td"));
            string strHaluka = tdElements[6].Text;
            float Haluka = float.Parse(strHaluka);
            if (Haluka == 1)
                return true;
            return false;
        }

        public void excelData()
        {
            string elementID;
            if (indecator == 0)
                elementID = "ContentUsersPage_GridMultiD1_LogShow_";
            else
                elementID = "ContentUsersPage_GridMultiD1_LogNotExist_";

            bool IsHalukaOk = CheckIfHalukaIsEqualToOne();
            if (IsHalukaOk)
            {
                Dictionary<string, float> dict = takeData(indecator, elementID);
                dictList.Add(dict);
            }
            indecator++;
        }

        public void pressReturn()
        {
            IWebElement returnbut = driver.FindElement(By.Id("ContentUsersPage_btHazara"));
            returnbut.Click();

        }

        public int GetNumberRows()
        {
            IWebElement tblElement = driver.FindElement(By.Id("ContentUsersPage_GridMultiD1"));
            var tblRows = tblElement.FindElements(By.CssSelector("tr"));
            return (tblRows.Count - 2);
        }
    }
}
