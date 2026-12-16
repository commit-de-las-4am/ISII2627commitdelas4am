using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.UCCompraModelos3D
{
    public class DetailCompraModelo3D_PO : PageObject
    {
        private By _compraId = By.Id("CompraId");
        private By _nombreApellidos = By.Id("NombreApellidos");
        private By _correoElectronico = By.Id("CorreoElectronico");
        private By _direccionFacturacion = By.Id("DireccionFacturacion");
        private By _metodoPago = By.Id("MetodoPago");
        private By _fechaCompra = By.Id("FechaCompra");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _purchasedModelos = By.Id("PurchasedModelos");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonNuevaCompra = By.Id("NuevaCompra");
        private By _errorsShown = By.Id("ErrorsShown");

        public DetailCompraModelo3D_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckCompraDetail(string nombreApellidos, string correo, string direccion, string metodoPago, string precioTotal)
        {
            WaitForBeingVisible(_compraId);
            bool hasId = _driver.FindElement(_compraId).Text.StartsWith("Compra #");
            bool clienteOk = _driver.FindElement(_nombreApellidos).Text.Contains(nombreApellidos);
            bool correoOk = _driver.FindElement(_correoElectronico).Text.Contains(correo);
            bool direccionOk = _driver.FindElement(_direccionFacturacion).Text.Contains(direccion);
            bool metodoPagoOk = _driver.FindElement(_metodoPago).Text.Contains(metodoPago);
            bool hasFecha = !string.IsNullOrWhiteSpace(_driver.FindElement(_fechaCompra).Text);
            bool precioOk = _driver.FindElement(_precioTotal).Text.Contains(precioTotal);
            bool totalFooterOk = _driver.FindElement(_totalPrice).Text.Contains(precioTotal);

            return hasId && clienteOk && correoOk && direccionOk && metodoPagoOk && hasFecha && precioOk && totalFooterOk;
        }

        public bool CheckPurchasedModelos(List<string[]> expectedModelos)
        {
            return CheckBodyTable(expectedModelos, _purchasedModelos);
        }

        public bool CheckModeloRowExists(string nombreModelo)
        {
            By rowId = By.Id($"ModeloData_{nombreModelo}");
            WaitForBeingVisible(rowId);
            return _driver.FindElement(rowId).Displayed;
        }

        // public void PressNuevaCompra()
        // {
        //     WaitForBeingClickable(_buttonNuevaCompra);
        //     _driver.FindElement(_buttonNuevaCompra).Click();
        // }

        // public bool CheckErrorMessage(string expectedError)
        // {
        //     WaitForBeingVisible(_errorsShown);
        //     return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        // }
    }
}
