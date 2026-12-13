using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCReservaImpresoras
{
    public class CreateReservaImpresora_PO : PageObject
    {
        private By _nombreCliente = By.Id("NombreCliente");
        private By _apellidosCliente = By.Id("ApellidosCliente");
        private By _direccionFacturacion = By.Id("DireccionFacturacion");
        private By _numeroTelefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _tableOfReservaItems = By.Id("TableOfReservaItems");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonModify = By.Id("ModifyImpresoras");
        private By _buttonSubmit = By.Id("Submit");
        private By _errorsShown = By.Id("ErrorsShown");
        private By _validationSummary = By.Id("ValidationSummary");
        private By _dialogConfirmacion = By.Id("DialogConfirmacion");
        private By _modalBody = By.Id("ModalBody");
        private By _buttonDialogCancel = By.Id("Button_DialogCancel");

        public CreateReservaImpresora_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillReservaForm(string nombre, string apellidos, string direccionFacturacion, string telefono, string metodoPago)
        {
            WaitForBeingClickable(_nombreCliente);
            _driver.FindElement(_nombreCliente).Clear();
            _driver.FindElement(_nombreCliente).SendKeys(nombre);

            _driver.FindElement(_apellidosCliente).Clear();
            _driver.FindElement(_apellidosCliente).SendKeys(apellidos);

            _driver.FindElement(_direccionFacturacion).Clear();
            _driver.FindElement(_direccionFacturacion).SendKeys(direccionFacturacion);

            _driver.FindElement(_numeroTelefono).Clear();
            _driver.FindElement(_numeroTelefono).SendKeys(telefono);

            if (!string.IsNullOrEmpty(metodoPago))
            {
                SelectElement select = new SelectElement(_driver.FindElement(_metodoPago));
                select.SelectByText(metodoPago);
            }
        }

        public void SelectTiempoReserva(int impresoraId, string tiempoTexto)
        {
            By selectTiempo = By.Id($"TiempoReserva_{impresoraId}");
            WaitForBeingClickable(selectTiempo);
            SelectElement select = new SelectElement(_driver.FindElement(selectTiempo));
            select.SelectByText(tiempoTexto);
        }

        public bool CheckReservaItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfReservaItems);
        }

        public string GetTotalPrice()
        {
            WaitForBeingVisible(_totalPrice);
            return _driver.FindElement(_totalPrice).Text;
        }

        public void PressModifyImpresoras()
        {
            WaitForBeingClickable(_buttonModify);
            _driver.FindElement(_buttonModify).Click();
        }

        public void PressSubmit()
        {
            WaitForBeingClickable(_buttonSubmit);
            _driver.FindElement(_buttonSubmit).Click();
        }

        public void ConfirmDialog()
        {
            WaitForBeingVisible(_dialogConfirmacion);
            PressOkModalDialog();
        }

        public void WaitForDialogOpen()
        {
            WaitForBeingVisible(_dialogConfirmacion);
        }

        public void CancelDialog()
        {
            WaitForBeingVisible(_dialogConfirmacion);
            WaitForBeingClickable(_buttonDialogCancel);
            _driver.FindElement(_buttonDialogCancel).Click();

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            wait.Until(d => d.FindElements(_dialogConfirmacion).Count == 0);
        }

        public bool IsDialogOpen()
        {
            try
            {
                var modals = _driver.FindElements(_dialogConfirmacion);
                return modals.Any(m => m.Displayed);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        }

        public bool CheckModalText(string expectedText)
        {
            WaitForBeingVisible(_modalBody);
            return _driver.FindElement(_modalBody).Text.Contains(expectedText);
        }

        public bool CheckValidationError(string expectedError = "")
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
            try
            {
                return wait.Until(d =>
                {
                    var validationEls = d.FindElements(_validationSummary);
                    if (validationEls.Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text) && e.Text.Contains(expectedError)))
                    {
                        return true;
                    }

                    var errorEls = d.FindElements(_errorsShown);
                    return errorEls.Any(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text) && e.Text.Contains(expectedError));
                });
            }
            catch (WebDriverTimeoutException)
            {
                return false;
            }
        }

        public bool CheckApiErrorMessage(string expectedError)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        }
    }
}
