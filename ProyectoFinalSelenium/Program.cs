using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using OpenQA.Selenium.Interactions;

class Program
{
    static void Main(string[] args)
    {
        foreach (var navegador in new[] { "chrome", "firefox", "edge" })
        {
            Console.WriteLine($"\n Ejecutando prueba en: {navegador.ToUpper()}");

            IWebDriver driver = navegador switch
            {
                "chrome" => new ChromeDriver(),
                "firefox" => new FirefoxDriver(),
                "edge" => new EdgeDriver(),
                _ => throw new Exception("Navegador no soportado")
            };

            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            driver.Manage().Window.Maximize();

            try
            {
                //  1. Registro de usuario
                driver.Navigate().GoToUrl("https://demoqa.com/text-box");
                driver.FindElement(By.Id("userName")).SendKeys("Nana Tester");
                driver.FindElement(By.Id("userEmail")).SendKeys("nana@ejemplo.com");
                driver.FindElement(By.Id("currentAddress")).SendKeys("Calle 123");
                driver.FindElement(By.Id("permanentAddress")).SendKeys("Avenida Selenium 456");
                ScrollAndClick(driver, wait, By.Id("submit"));
                Console.WriteLine("Formulario de registro completado");

                // 2. Validación de errores (email inválido)
                driver.Navigate().GoToUrl("https://demoqa.com/text-box");
                driver.FindElement(By.Id("userName")).SendKeys("Error Tester");
                driver.FindElement(By.Id("userEmail")).SendKeys("correo-invalido");
                ScrollAndClick(driver, wait, By.Id("submit"));
                var emailClass = driver.FindElement(By.Id("userEmail")).GetAttribute("class");
                bool hayError = emailClass.Contains("field-error") || emailClass.Contains("is-invalid");
                Console.WriteLine(hayError ? " Se detectó error de validación en el email" : " No se detectó el error esperado");

                //  3. Interacciones con botones
                driver.Navigate().GoToUrl("https://demoqa.com/buttons");

                // Doble clic
                var doubleClickBtn = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("doubleClickBtn")));
                ScrollIntoView(driver, doubleClickBtn);
                new Actions(driver).DoubleClick(doubleClickBtn).Perform();
                Console.WriteLine(" Doble clic realizado");

                // Clic derecho
                var rightClickBtn = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("rightClickBtn")));
                ScrollIntoView(driver, rightClickBtn);
                new Actions(driver).ContextClick(rightClickBtn).Perform();
                Console.WriteLine(" Clic derecho realizado");

                // Clic normal (verificación de existencia)
                if (driver.FindElements(By.XPath("//button[text()='Click Me']")).Count > 0)
                {
                    var clickMeBtn = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//button[text()='Click Me']")));
                    ScrollIntoView(driver, clickMeBtn);
                    clickMeBtn.Click();
                    Console.WriteLine(" Clic normal realizado");
                }
                else
                {
                    Console.WriteLine(" Botón 'Click Me' no encontrado");
                }

                //  4. Selección de checkbox
                driver.Navigate().GoToUrl("https://demoqa.com/checkbox");
                var toggle = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".rct-collapse")));
                toggle.Click();
                var checkbox = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector(".rct-node .rct-checkbox")));
                checkbox.Click();
                Console.WriteLine(" Checkbox seleccionado");

                // ✅ 5. Dropdown con selección
                driver.Navigate().GoToUrl("https://demoqa.com/select-menu");
                var dropdown = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("oldSelectMenu")));
                new SelectElement(dropdown).SelectByText("Purple");
                Console.WriteLine(" Opción 'Purple' seleccionada en dropdown");

                //  6. Manejo de alerta
                driver.Navigate().GoToUrl("https://demoqa.com/alerts");
                var alertBtn = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("alertButton")));
                alertBtn.Click();
                wait.Until(ExpectedConditions.AlertIsPresent());
                var alert = driver.SwitchTo().Alert();
                Console.WriteLine($" Alerta recibida: {alert.Text}");
                alert.Accept();
                Console.WriteLine(" Alerta aceptada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Error en {navegador.ToUpper()}: {ex.Message}");
            }
            finally
            {
                driver.Quit();
            }
        }

        Console.WriteLine("\n Pruebas completadas en todos los navegadores.");
    }

    // 🔧 Métodos auxiliares
    static void ScrollAndClick(IWebDriver driver, WebDriverWait wait, By locator)
    {
        var element = wait.Until(ExpectedConditions.ElementToBeClickable(locator));
        ScrollIntoView(driver, element);
        element.Click();
    }

    static void ScrollIntoView(IWebDriver driver, IWebElement element)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
    }
}
