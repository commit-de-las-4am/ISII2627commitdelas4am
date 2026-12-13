using AppForSEII.UIT.Shared;
using OpenQA.Selenium;

namespace AppForSEII.UIT.UCCompraAccesorios
{
    public class DetailCompraAccesorios_PO : PageObject
    {
        private By _compraId = By.Id("CompraId");
        private By _fechaCompra = By.Id("FechaCompra");
        private By _direccionEnvio = By.Id("DireccionEnvio");
        private By _precioTotal = By.Id("PrecioTotal");
        private By _purchasedAccesorios = By.Id("PurchasedAccesorios");
        private By _totalPrice = By.Id("TotalPrice");
        private By _buttonNuevaCompra = By.Id("NuevaCompra");
        private By _errorsShown = By.Id("ErrorsShown");

        public DetailCompraAccesorios_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output)
        {
        }

        public bool CheckCompraDetail(string direccionEnvio, string precioTotal)
        {
            WaitForBeingVisible(_compraId);
            bool hasId = _driver.FindElement(_compraId).Text.StartsWith("Compra #");
            bool hasFecha = !string.IsNullOrWhiteSpace(_driver.FindElement(_fechaCompra).Text);
            bool direccionOk = _driver.FindElement(_direccionEnvio).Text.Contains(direccionEnvio);
            bool precioOk = _driver.FindElement(_precioTotal).Text.Contains(precioTotal);
            bool totalFooterOk = _driver.FindElement(_totalPrice).Text.Contains(precioTotal);

            return hasId && hasFecha && direccionOk && precioOk && totalFooterOk;
        }

        public bool CheckPurchasedAccesorios(List<string[]> expectedAccesorios)
        {
            return CheckBodyTable(expectedAccesorios, _purchasedAccesorios);
        }

        public bool CheckAccesorioRowExists(string nombreAccesorio)
        {
            By rowId = By.Id($"AccesorioData_{nombreAccesorio}");
            WaitForBeingVisible(rowId);
            return _driver.FindElement(rowId).Displayed;
        }

        public void PressNuevaCompra()
        {
            WaitForBeingClickable(_buttonNuevaCompra);
            _driver.FindElement(_buttonNuevaCompra).Click();
        }

        public bool CheckErrorMessage(string expectedError)
        {
            WaitForBeingVisible(_errorsShown);
            return _driver.FindElement(_errorsShown).Text.Contains(expectedError);
        }
    }
}