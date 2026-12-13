using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraAccesorios
{
    public class CreateCompraAccesorios_PO : PageObject
    {
        private By _nombreCliente = By.Id("NombreCliente");
        private By _apellidosCliente = By.Id("ApellidosCliente");
        private By _direccionEnvio = By.Id("DireccionEnvio");
        private By _numeroTelefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _tableOfCompraItems = By.Id("TableOfCompraItems");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonModify = By.Id("ModifyAccesorios");
        private By _buttonSubmit = By.Id("Submit");
        private By _errorsShown = By.Id("ErrorsShown");
        private By _validationSummary = By.Id("ValidationSummary");
        private By _dialogConfirmacion = By.Id("DialogConfirmacion");
        private By _modalBody = By.Id("ModalBody");

        public CreateCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public void FillCompraForm(string nombre, string apellidos, string direccion, string telefono, string metodoPago)
        {
            WaitForBeingClickable(_nombreCliente);
            _driver.FindElement(_nombreCliente).Clear();
            _driver.FindElement(_nombreCliente).SendKeys(nombre);

            _driver.FindElement(_apellidosCliente).Clear();
            _driver.FindElement(_apellidosCliente).SendKeys(apellidos);

            _driver.FindElement(_direccionEnvio).Clear();
            _driver.FindElement(_direccionEnvio).SendKeys(direccion);

            _driver.FindElement(_numeroTelefono).Clear();
            _driver.FindElement(_numeroTelefono).SendKeys(telefono);

            if (!string.IsNullOrEmpty(metodoPago))
            {
                SelectElement select = new SelectElement(_driver.FindElement(_metodoPago));
                select.SelectByText(metodoPago);
            }
        }

        public bool CheckCompraItems(List<string[]> expectedItems)
        {
            return CheckBodyTable(expectedItems, _tableOfCompraItems);
        }

        public string GetTotalPrice()
        {
            WaitForBeingVisible(_totalPrice);
            return _driver.FindElement(_totalPrice).Text;
        }

        public void PressModifyAccesorios()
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

        public bool CheckModalText(string expectedText)
        {
            WaitForBeingVisible(_modalBody);
            return _driver.FindElement(_modalBody).Text.Contains(expectedText);
        }

        public bool CheckValidationError(string expectedError = "")
        {
            WaitForBeingVisible(_validationSummary);
            var text = _driver.FindElement(_validationSummary).Text;
            return !string.IsNullOrWhiteSpace(text) && text.Contains(expectedError);
        }

        public bool CheckApiErrorMessage(string expectedError)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        }
    }
}