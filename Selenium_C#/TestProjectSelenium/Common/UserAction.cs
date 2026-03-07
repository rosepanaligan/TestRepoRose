using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.DevTools;

namespace TestProjectSelenium.Common
{
    internal class UserAction
    {
        IWebDriver driver;

        //Click Element
        internal void Click(IWebElement element)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(60));

            Actions actions = new Actions(driver);
            wait.Until(ExpectedConditions.ElementToBeClickable(element));
            actions.Click();
        }

       
    }
}
