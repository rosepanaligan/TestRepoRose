using AngleSharp;
using Microsoft.Extensions.Configuration;
using NUnit.Framework.Internal.Execution;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;



namespace TestProjectSelenium.Common
{
    internal class Drivers : UserAction
    {
        static string configPath = AppContext.BaseDirectory;
        internal IConfigurationRoot config = new ConfigurationBuilder()
                .SetBasePath(configPath)
                .AddJsonFile("AppSettings.json", optional: false, reloadOnChange: true)
                .Build();
        IWebDriver driver;

        internal IWebDriver GetDriver(string? browser = "Browser", string? url = "Url")
        {
            Console.WriteLine($"config path is {configPath}"); 

            //Call from the json file
            browser = config["AppSettings:Browser"];
            url = config["AppSettings:Url"];
            
            Console.WriteLine($"Browser used is {browser}");
            Console.WriteLine($"The URL is {url}");

            if (url == null || browser == null)
            {
                throw new ArgumentNullException($"{url} and {browser} is null ");
            }

            switch (browser.ToLower())
            {
                case "edge":
                    EdgeOptions edgeOptions = new EdgeOptions();
                    driver = new EdgeDriver(edgeOptions);
                    break;
                case "chrome":
                    ChromeOptions chromeOptions = new ChromeOptions();
                    driver = new ChromeDriver();
                    break;
                default:
                    throw new ArgumentException($"{browser} is not supported");
            }

            driver.Manage().Window.Maximize();

            return driver;
        }

        //Navigate to Auth Page
        internal void NavigateToAuthPage(string? username = "Username", string? pass = "Password", string? url = "Url")
        {
            username = config["AppSettings:Credentials:Username"];
            pass = config["AppSettings:Credentials:Password"];
            url = config["AppSettings:Url"];
            string authUrl = $"https://{username}:{pass}@{url}/basic_auth";

            if (authUrl == null)
            {
                throw new ArgumentNullException($"{authUrl} is null ");
            }
            driver.Navigate().GoToUrl(authUrl);     
        }

        //Navigate to Page
        internal void NavigateToHomePage(string? url = "Url")
        {
            url = config["AppSettings:Url"];
            string homePage = $"https://{url}";

            if (homePage == null)
            {
                throw new ArgumentNullException($"{homePage} is null ");
            }
            driver.Navigate().GoToUrl(homePage);
        }
    }
}
