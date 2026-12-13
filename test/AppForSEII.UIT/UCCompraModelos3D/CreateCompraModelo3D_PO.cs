using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraModelos3D
{
    public class CreateCompraModelo3D_PO : PageObject
    {
        private By _nombreCliente = By.Id("NombreCliente");
        private By _apellidosCliente = By.Id("ApellidosCliente");
        private By _correoElectronico = By.Id("CorreoElectronico");
        private By _direccionFacturacion = By.Id("DireccionFacturacion");
        private By _metodoPago = By.Id("MetodoPago");
        private By _descripcion = By.Id("Descripcion");
        private By _tableOfCompraModelos = By.Id("TableOfCompraModelos");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonModify = By.Id("ModifyModelos");
        private By _buttonSubmit = By.Id("Submit");
        private By _errorsShown = By.Id("ErrorsShown");
        private By _validationSummary = By.Id("ValidationSummary");
        private By _dialogConfirmacion = By.Id("DialogConfirmacion");
        private By _buttonDialogCancel = By.Id("Button_DialogCancel");

        public CreateCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillCompraForm(string nombre, string apellidos, string correo, string direccion, string metodoPago, string descripcion = "")
        {
            WaitForBeingClickable(_nombreCliente);
            _driver.FindElement(_nombreCliente).Clear();
            _driver.FindElement(_nombreCliente).SendKeys(nombre);

            _driver.FindElement(_apellidosCliente).Clear();
            _driver.FindElement(_apellidosCliente).SendKeys(apellidos);

            _driver.FindElement(_correoElectronico).Clear();
            _driver.FindElement(_correoElectronico).SendKeys(correo);

            _driver.FindElement(_direccionFacturacion).Clear();
            _driver.FindElement(_direccionFacturacion).SendKeys(direccion);

            if (!string.IsNullOrEmpty(metodoPago))
            {
                SelectElement select = new SelectElement(_driver.FindElement(_metodoPago));
                select.SelectByText(metodoPago);
            }

            _driver.FindElement(_descripcion).Clear();
            if (!string.IsNullOrEmpty(descripcion))
            {
                _driver.FindElement(_descripcion).SendKeys(descripcion);
            }
        }

        public void SetCantidadLicencias(int modeloId, int cantidad)
        {
            By inputCantidad = By.Id($"CantidadLicencias_{modeloId}");
            WaitForBeingClickable(inputCantidad);
            var el = _driver.FindElement(inputCantidad);
            el.SendKeys(Keys.Control + "a");
            el.SendKeys(cantidad.ToString());
            el.SendKeys(Keys.Tab);
        }

        public bool CheckAvisoLicenciaVisible(int modeloId)
        {
            By aviso = By.Id($"avisoLicencia_{modeloId}");
            WaitForBeingVisible(aviso);
            return _driver.FindElement(aviso).Displayed && !string.IsNullOrWhiteSpace(_driver.FindElement(aviso).Text);
        }

        public bool CheckCompraItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfCompraModelos);
        }

        public string GetTotalPrice()
        {
            WaitForBeingVisible(_totalPrice);
            return _driver.FindElement(_totalPrice).Text;
        }

        public void PressModifyModelos()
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

        public void CancelDialog()
        {
            WaitForBeingVisible(_dialogConfirmacion);
            WaitForBeingClickable(_buttonDialogCancel);
            _driver.FindElement(_buttonDialogCancel).Click();
        }

        public bool IsDialogOpen()
        {
            try
            {
                return _driver.FindElement(_dialogConfirmacion).Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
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
