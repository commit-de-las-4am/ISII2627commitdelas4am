using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraAccesorios
{
    public class SelectAccesoriosForPurchase_PO : PageObject
    {
        private By _inputNombre = By.Id("inputNombre");
        private By _selectCategoria = By.Id("selectCategoria");
        private By _inputCompatibilidad = By.Id("inputCompatibilidad");
        private By _buttonSearch = By.Id("searchAccesorios");
        private By _tableOfAccesorios = By.Id("TableOfAccesorios");
        private By _noAccesoriosMessage = By.Id("NoAccesoriosMessage");
        private By _emptyCartMessage = By.Id("EmptyCartMessage");
        private By _totalCartPrice = By.Id("TotalCartPrice");
        private By _buttonProceed = By.Id("proceedToPurchase");
        private By _errorsShown = By.Id("ErrorsShown");

        public SelectAccesoriosForPurchase_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void ClickElementByIdSafe(By idElement)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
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

        public void SearchAccesorios(string nombre, string categoria, string compatibilidad)
        {
            WaitForBeingClickable(_inputNombre);
            _driver.FindElement(_inputNombre).Clear();
            _driver.FindElement(_inputNombre).SendKeys(nombre);

            SelectElement select = new SelectElement(_driver.FindElement(_selectCategoria));
            if (string.IsNullOrEmpty(categoria))
            {
                select.SelectByValue("");
            }
            else
            {
                select.SelectByValue(categoria);
            }

            _driver.FindElement(_inputCompatibilidad).Clear();
            _driver.FindElement(_inputCompatibilidad).SendKeys(compatibilidad);

            ClickElementByIdSafe(_buttonSearch);
        }

        public bool CheckListOfAccesorios(List<string[]> expectedAccesorios)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => CheckBodyTable(expectedAccesorios, _tableOfAccesorios));
            }
            catch (WebDriverTimeoutException)
            {
                return CheckBodyTable(expectedAccesorios, _tableOfAccesorios);
            }
        }

        public bool CheckNoAccesoriosMessage(string expectedMessage)
        {
            WaitForBeingVisible(_noAccesoriosMessage);
            return _driver.FindElement(_noAccesoriosMessage).Text.Contains(expectedMessage);
        }

        public void AddAccesorioToCart(string accesorioNombre)
        {
            ClickElementByIdSafe(By.Id($"accesorioToBuy_{accesorioNombre}"));
        }

        public void RemoveAccesorioFromCart(string accesorioNombre)
        {
            ClickElementByIdSafe(By.Id($"removeAccesorio_{accesorioNombre}"));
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