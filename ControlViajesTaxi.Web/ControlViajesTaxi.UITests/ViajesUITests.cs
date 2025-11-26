using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using Xunit;

namespace ControlViajesTaxi.UITests
{
    public class ViajesUITests
    {
        private readonly string baseUrl = "https://localhost:7230"; 
        private IWebDriver driver;

        public ViajesUITests()
        {
            
            ChromeOptions options = new ChromeOptions();
            driver = new ChromeDriver(options);
        }

        [Fact]
        public void RegistrarViajeLocal_Test()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "/Viajes/CreateLocal");

            
            driver.FindElement(By.Id("ChoferId")).SendKeys("1");
            driver.FindElement(By.Name("DistanciaKm")).SendKeys("5.0");
            driver.FindElement(By.Name("Distrito")).SendKeys("San Isidro");
            

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            
            string pageSource = driver.PageSource;
            Assert.Contains("San Isidro", pageSource);
        }

        
        public void Dispose()
        {
            driver.Quit();
        }
    }
    }
