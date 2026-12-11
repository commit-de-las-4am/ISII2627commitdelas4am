using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.UCReservaImpresoras
{
    public class DetailReservaImpresora_PO : PageObject
    {
        private By _reservaId = By.Id("ReservaId");
        private By _nombreApellidos = By.Id("NombreApellidos");
        private By _direccionFacturacion = By.Id("DireccionFacturacion");
        private By _numeroTelefono = By.Id("NumeroTelefono");
        private By _metodoPago = By.Id("MetodoPago");
        private By _fechaReserva = By.Id("FechaReserva");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _reservedImpresoras = By.Id("ReservedImpresoras");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonNuevaReserva = By.Id("NuevaReserva");
        private By _errorsShown = By.Id("ErrorsShown");

        public DetailReservaImpresora_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckReservaDetail(string nombreApellidos, string direccionFacturacion, string telefono, string metodoPago, string precioTotal)
        {
            WaitForBeingVisible(_reservaId);
            bool hasId = _driver.FindElement(_reservaId).Text.StartsWith("Reserva #");
            bool clienteOk = _driver.FindElement(_nombreApellidos).Text.Contains(nombreApellidos);
            bool direccionOk = _driver.FindElement(_direccionFacturacion).Text.Contains(direccionFacturacion);
            bool telefonoOk = _driver.FindElement(_numeroTelefono).Text.Contains(telefono);
            bool metodoPagoOk = _driver.FindElement(_metodoPago).Text.Contains(metodoPago);
            bool hasFecha = !string.IsNullOrWhiteSpace(_driver.FindElement(_fechaReserva).Text);
            bool precioOk = _driver.FindElement(_precioTotal).Text.Contains(precioTotal);
            bool totalFooterOk = _driver.FindElement(_totalPrice).Text.Contains(precioTotal);

            return hasId && clienteOk && direccionOk && telefonoOk && metodoPagoOk && hasFecha && precioOk && totalFooterOk;
        }

        public bool CheckReservedImpresoras(List<string[]> expectedImpresoras)
        {
            return CheckBodyTable(expectedImpresoras, _reservedImpresoras);
        }

        public bool CheckImpresoraRowExists(string nombreImpresora)
        {
            By rowId = By.Id($"ImpresoraData_{nombreImpresora}");
            WaitForBeingVisible(rowId);
            return _driver.FindElement(rowId).Displayed;
        }

        public void PressNuevaReserva()
        {
            WaitForBeingClickable(_buttonNuevaReserva);
            _driver.FindElement(_buttonNuevaReserva).Click();
        }

        public bool CheckErrorMessage(string expectedError)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        }
    }
}
