using AngleSharp;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumExtras.WaitHelpers;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using TestProjectSelenium.Common;

namespace TestProjectSelenium.PageObjects
{
    internal class TheInternetPage : UserAction
    {
        private IWebDriver driver;
        public TheInternetPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        #region Objects
        List<IWebElement> lnkHomepage => driver.FindElements(By.XPath("//li//a[@href]")).ToList();
        IWebElement txtSuccessLogin => driver.FindElement(By.CssSelector("p"));
        #endregion

        /// <summary>
        /// Method to enter text 
        /// Created by: rose panaligan
        /// Created date: 3/6/2026
        /// </summary>
        internal List<String> CheckAllList()
        {
            List<string> linksList = new List<string>();

            foreach (var link in lnkHomepage)
            {
                string? href = link.GetAttribute("href");
                string text = link.Text.Trim();

                // Print for debug
                Console.WriteLine($"{text} > {href}");

                // Add to the list
                linksList.Add(href);
            }

            return linksList;
        }

        /// <summary>
        /// Method to verify success login
        /// 
        /// </summary>
        internal bool VerifySuccessLogin(string text)
        {
            if (txtSuccessLogin.Text == text)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

    }
}
