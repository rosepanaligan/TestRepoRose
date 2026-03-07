using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TestProjectSelenium.Common;
using TestProjectSelenium.PageObjects;

namespace TestProjectSelenium
{
    internal class Tests : Drivers
    {
        IWebDriver driver;
        #region Global variables
        string successLogin = "Congratulations! You must have the proper credentials.";
        #endregion

        [SetUp]
        public void Setup()
        {
            driver = GetDriver();
        }

        [Test, Order(1)]
        public void CheckSiteHasListofPages()
        {
            //1. Navigate to the Internet page
            Console.WriteLine("1. Navigate to the Internet page");
            NavigateToHomePage();

            //2. Instantiate page
            Console.WriteLine("2. Instantiate page");
            TheInternetPage theInternetPage = new TheInternetPage(driver);    

            //3. Verify the list in homepage
            Console.WriteLine("3. Verify the list in homepage");
            List<String> mainLink = theInternetPage.CheckAllList();

            //4. Verify if list are equal
            Console.WriteLine("4. Verify if list are equal");
            Assert.IsTrue(mainLink.Count == 44);
        }

        [Test, Order(2)]
        public void BasicAuthAllowsValidatedAccess()
        {
            //1. Navigate to the Internet page
            Console.WriteLine("1. Navigate to the Internet page");
            NavigateToAuthPage();

            //2. Instantiate page
            Console.WriteLine("2. Instantiate page");
            TheInternetPage theInternetPage = new TheInternetPage(driver);

            //3. Verify user login successfully
            Console.WriteLine("3. Verify user login successfully");
            bool isTrue = theInternetPage.VerifySuccessLogin(successLogin);

            //4. Check the results
            Console.WriteLine("4. Check the results");
            Assert.IsTrue(isTrue);
        }

        [TearDown]
        public void Teardown()
        {
            driver.Quit();
            driver.Dispose();
        }
    }
}