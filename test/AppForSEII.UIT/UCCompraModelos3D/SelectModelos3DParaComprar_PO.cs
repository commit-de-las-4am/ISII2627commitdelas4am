using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraModelos3D
{
    public class SelectModelos3DParaComprar_PO : PageObject
    {
        private By _inputNombre = By.Id("inputNombreModelo");
        private By _inputCategoria = By.Id("inputCategoriaModelo");
        private By _buttonSearch = By.Id("searchModelos");
        private By _tableOfModelos = By.Id("TableOfModelos");
        private By _noModelosMessage = By.Id("NoModelosMessage");
        private By _emptyCartMessage = By.Id("EmptyCartMessage");
        private By _totalCartPrice = By.Id("TotalCartPrice");
        private By _buttonProceed = By.Id("proceedToPurchaseModelos");
        private By _errorsShown = By.Id("ErrorsShown");

        public SelectModelos3DParaComprar_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void ClickElementByIdSafe(By idElement)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                          typeof(StaleElementReferenceException),
                          typeof(ElementClickInterceptedException));
            wait.Until(d =>
            {
                var el = d.FindElement(idElement);
                if (el.Displayed && el.Enabled)
                {
                    el.Click();
                    return true;
                }
                return false;
            });
        }

        public void SearchModelos(string nombre, string categoria)
        {
            WaitForBeingClickable(_inputNombre);
            _driver.FindElement(_inputNombre).Clear();
            _driver.FindElement(_inputNombre).SendKeys(nombre);

            _driver.FindElement(_inputCategoria).Clear();
            _driver.FindElement(_inputCategoria).SendKeys(categoria);

            ClickElementByIdSafe(_buttonSearch);
        }

        public bool CheckListOfModelos(List<string[]> expectedModelos)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => CheckBodyTable(expectedModelos, _tableOfModelos));
            }
            catch (WebDriverTimeoutException)
            {
                return CheckBodyTable(expectedModelos, _tableOfModelos);
            }
        }

        public bool CheckNoModelosMessage(string expectedMessage)
        {
            WaitForBeingVisible(_noModelosMessage);
            return _driver.FindElement(_noModelosMessage).Text.Contains(expectedMessage);
        }

        public void AddModeloToCart(string modeloNombre)
        {
            ClickElementByIdSafe(By.Id($"modeloToBuy_{modeloNombre}"));
        }

        public void RemoveModeloFromCart(string modeloNombre)
        {
            ClickElementByIdSafe(By.Id($"removeModelo_{modeloNombre}"));
        }

        public bool IsProceedButtonEnabled()
        {
            WaitForBeingVisible(_buttonProceed);
            return _driver.FindElement(_buttonProceed).Enabled;
        }

        public bool CheckEmptyCartMessage()
        {
            WaitForBeingVisible(_emptyCartMessage);
            return _driver.FindElement(_emptyCartMessage).Displayed;
        }

        public string GetTotalCartPrice()
        {
            WaitForBeingVisible(_totalCartPrice);
            return _driver.FindElement(_totalCartPrice).Text;
        }

        public void ProceedToPurchase()
        {
            ClickElementByIdSafe(_buttonProceed);
        }

        public bool CheckErrorMessage(string expectedError)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        }
    }
}
