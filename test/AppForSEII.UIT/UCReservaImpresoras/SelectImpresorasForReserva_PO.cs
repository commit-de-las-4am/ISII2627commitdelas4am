using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCReservaImpresoras
{
    public class SelectImpresorasForReserva_PO : PageObject
    {
        private By _inputNombre = By.Id("inputNombre");
        private By _selectTipo = By.Id("selectTipo");
        private By _buttonSearch = By.Id("searchImpresoras");
        private By _tableOfImpresoras = By.Id("TableOfImpresoras");
        private By _noImpresorasMessage = By.Id("NoImpresorasMessage");
        private By _emptyCartMessage = By.Id("EmptyCartMessage");
        private By _totalCartPrice = By.Id("TotalCartPrice");
        private By _buttonProceed = By.Id("proceedToReserve");
        private By _errorsShown = By.Id("ErrorsShown");

        public SelectImpresorasForReserva_PO(IWebDriver driver, ITestOutputHelper output)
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

        public void SearchImpresoras(string nombre, string tipo)
        {
            WaitForBeingClickable(_inputNombre);
            _driver.FindElement(_inputNombre).Clear();
            _driver.FindElement(_inputNombre).SendKeys(nombre);

            SelectElement select = new SelectElement(_driver.FindElement(_selectTipo));
            if (string.IsNullOrEmpty(tipo))
            {
                select.SelectByValue("");
            }
            else
            {
                select.SelectByValue(tipo);
            }

            ClickElementByIdSafe(_buttonSearch);
        }

        public bool CheckListOfImpresoras(List<string[]> expectedImpresoras)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d => CheckBodyTable(expectedImpresoras, _tableOfImpresoras));
            }
            catch (WebDriverTimeoutException)
            {
                return CheckBodyTable(expectedImpresoras, _tableOfImpresoras);
            }
        }

        public bool CheckNoImpresorasMessage(string expectedMessage)
        {
            WaitForBeingVisible(_noImpresorasMessage);
            return _driver.FindElement(_noImpresorasMessage).Text.Contains(expectedMessage);
        }

        public void AddImpresoraToCart(string impresoraNombre)
        {
            ClickElementByIdSafe(By.Id($"impresoraToReserve_{impresoraNombre}"));
        }

        public void RemoveImpresoraFromCart(string impresoraNombre)
        {
            ClickElementByIdSafe(By.Id($"removeImpresora_{impresoraNombre}"));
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

        public void ProceedToReserve()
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
