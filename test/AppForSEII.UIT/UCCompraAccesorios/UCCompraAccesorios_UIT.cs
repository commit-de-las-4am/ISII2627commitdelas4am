using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraAccesorios
{
    public class UCCompraAccesorios_UIT : UC_UIT
    {
        private SelectAccesoriosForPurchase_PO _selectPO;
        private CreateCompraAccesorios_PO _createPO;
        private DetailCompraAccesorios_PO _detailPO;

        private const string accesorioNombre1 = "Bobina PLA Rojo";
        private const string accesorioCategoria1 = "Repuestos";
        private const string accesorioCompatibilidad1 = "Cualquier impresora FDM";
        private const decimal accesorioPrecio1 = 19.99m;

        private const string accesorioNombre2 = "Boquilla Latón 0.4mm";
        private const string accesorioCategoria2 = "Boquillas";
        private const string accesorioCompatibilidad2 = "Creality Ender 3";
        private const decimal accesorioPrecio2 = 4.50m;

        public UCCompraAccesorios_UIT(ITestOutputHelper output) : base(output)
        {
            _selectPO = new SelectAccesoriosForPurchase_PO(_driver, _output);
            _createPO = new CreateCompraAccesorios_PO(_driver, _output);
            _detailPO = new DetailCompraAccesorios_PO(_driver, _output);
        }

        private void LoginConById(string email, string password)
        {
            _driver.Navigate().GoToUrl(_URI + "Account/Login");
            By inputEmail = By.Id("Input.Email");
            By inputPassword = By.Id("Input.Password");
            By btnLogin = By.Id("LoginSubmit");

            _selectPO.WaitForBeingClickable(inputEmail);
            _driver.FindElement(inputEmail).Clear();
            _driver.FindElement(inputEmail).SendKeys(email);

            _driver.FindElement(inputPassword).Clear();
            _driver.FindElement(inputPassword).SendKeys(password);

            _selectPO.ClickElementByIdSafe(btnLogin);

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            wait.Until(d => !d.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase));
        }

        private void Precondition_NavegarAComprarAccesorios()
        {
            LoginConById("elena@uclm.es", "Password1234%");
            Initial_step_opening_the_web_page();
            _selectPO.ClickElementByIdSafe(By.Id("CreatePurchase"));

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            try
            {
                wait.Until(d => d.FindElements(By.Id("TableOfAccesorios")).Any(e => e.Displayed));
            }
            catch (WebDriverTimeoutException)
            {
                if (_driver.Url.Contains("Account/Login", StringComparison.OrdinalIgnoreCase))
                {
                    LoginConById("elena@uclm.es", "Password1234%");
                }
                _driver.Navigate().GoToUrl(_URI + "compraaccesorios/selectaccesoriosforpurchase");
                wait.Until(d => d.FindElements(By.Id("TableOfAccesorios")).Any(e => e.Displayed));
            }
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP1_FlujoBasico_CompraCorrecta()
        {
            Precondition_NavegarAComprarAccesorios();

            string nombreCliente = "Jorge";
            string apellidosCliente = "García López";
            string direccionEnvio = "Calle Mayor 10, Albacete";
            string telefono = "600123456";
            string metodoPago = "Tarjeta de Crédito";
            string precioUnitarioStr = $"{accesorioPrecio1:0.00} €";

            var expectedCreateItems = new List<string[]>
            {
                new string[] { accesorioNombre1 }
            };

            var expectedDetailItems = new List<string[]>
            {
                new string[] { accesorioNombre1, "1", precioUnitarioStr, precioUnitarioStr }
            };

            _selectPO.AddAccesorioToCart(accesorioNombre1);
            _selectPO.ProceedToPurchase();

            Assert.True(_createPO.CheckCompraItems(expectedCreateItems));
            _createPO.FillCompraForm(nombreCliente, apellidosCliente, direccionEnvio, telefono, metodoPago);
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_detailPO.CheckCompraDetail(direccionEnvio, precioUnitarioStr));
            Assert.True(_detailPO.CheckAccesorioRowExists(accesorioNombre1));
            Assert.True(_detailPO.CheckPurchasedAccesorios(expectedDetailItems));
        }

        [Theory]
        [InlineData("Bobina", "", "", accesorioNombre1, accesorioCategoria1, accesorioCompatibilidad1, 19.99)]
        [InlineData("", "Boquillas", "", accesorioNombre2, accesorioCategoria2, accesorioCompatibilidad2, 4.50)]
        [InlineData("", "", "Ender 3", accesorioNombre2, accesorioCategoria2, accesorioCompatibilidad2, 4.50)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP2_FlujoAlternativo_FiltrarAccesoriosConResultados(
            string filtroNombre, string filtroCategoria, string filtroCompatibilidad,
            string expectedNombre, string expectedCategoria, string expectedCompatibilidad, decimal expectedPrecio)
        {
            Precondition_NavegarAComprarAccesorios();
            var expectedRows = new List<string[]>
            {
                new string[] { expectedNombre, expectedCategoria, expectedCompatibilidad, $"{expectedPrecio:0.00} €" }
            };

            _selectPO.SearchAccesorios(filtroNombre, filtroCategoria, filtroCompatibilidad);

            Assert.True(_selectPO.CheckListOfAccesorios(expectedRows));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP3_FlujoAlternativo_FiltrarAccesoriosSinResultados()
        {
            Precondition_NavegarAComprarAccesorios();

            _selectPO.SearchAccesorios("AccesorioInexistenteXYZ", "", "");

            Assert.True(_selectPO.CheckNoAccesoriosMessage("No hay accesorios disponibles con esos filtros."));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP4_FlujoAlternativo_CarritoVacioYQuitarAccesorio()
        {
            Precondition_NavegarAComprarAccesorios();

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());

            _selectPO.AddAccesorioToCart(accesorioNombre1);
            Assert.True(_selectPO.IsProceedButtonEnabled());

            _selectPO.RemoveAccesorioFromCart(accesorioNombre1);

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP5_FlujoAlternativo_ModificarAccesoriosSeleccionados()
        {
            Precondition_NavegarAComprarAccesorios();
            _selectPO.AddAccesorioToCart(accesorioNombre1);
            _selectPO.AddAccesorioToCart(accesorioNombre2);
            _selectPO.ProceedToPurchase();

            var expectedBeforeModify = new List<string[]>
            {
                new string[] { accesorioNombre1 },
                new string[] { accesorioNombre2 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedBeforeModify));

            _createPO.PressModifyAccesorios();
            _selectPO.RemoveAccesorioFromCart(accesorioNombre2);
            _selectPO.ProceedToPurchase();

            var expectedAfterModify = new List<string[]>
            {
                new string[] { accesorioNombre1 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedAfterModify));
        }

        [Theory]
        [InlineData("", "García", "Calle Mayor 10", "600123456")]
        [InlineData("Jorge", "", "Calle Mayor 10", "600123456")]
        [InlineData("Jorge", "García", "", "600123456")]
        [InlineData("Jorge", "García", "Calle Mayor 10", "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_CP6_FlujoAlternativo_CamposObligatoriosVacios(
            string nombre, string apellidos, string direccion, string telefono)
        {
            Precondition_NavegarAComprarAccesorios();
            _selectPO.AddAccesorioToCart(accesorioNombre1);
            _selectPO.ProceedToPurchase();

            _createPO.FillCompraForm(nombre, apellidos, direccion, telefono, "PayPal");
            _createPO.PressSubmit();

            Assert.True(_createPO.CheckValidationError());
        }
        [Theory]
        [InlineData(accesorioCategoria2, "Bobina", "Jorge", "García López", "Calle Mayor 10, Albacete", "600123456", "Tarjeta de Crédito")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC1_BF_AF2_2_AF2_2_AF7_2_Exam(
            string filtroCategoria, string filtroNombre,
            string nombre, string apellidos, string direccion, string telefono, string metodoPago)
        {
            Precondition_NavegarAComprarAccesorios();
            string precioTotalAntes = $"{(accesorioPrecio2 * 2 + accesorioPrecio1):0.00} €";
            string precioUnitarioFinal = $"{accesorioPrecio1:0.00} €";

            //1 2
            _selectPO.SearchAccesorios("", filtroCategoria, "");
            _selectPO.AddAccesorioToCart(accesorioNombre2);
            _selectPO.AddAccesorioToCart(accesorioNombre2);

            //3 4
            _selectPO.SearchAccesorios(filtroNombre, "", "");
            _selectPO.AddAccesorioToCart(accesorioNombre1);

            //5
            _selectPO.ProceedToPurchase();
            var expectedBeforeModify = new List<string[]>
            {
                new string[] { accesorioNombre2 },
                new string[] { accesorioNombre1 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedBeforeModify));
            Assert.Contains(precioTotalAntes, _createPO.GetTotalPrice());

            _createPO.PressModifyAccesorios();

            //
            _selectPO.RemoveAccesorioFromCart(accesorioNombre2);
            _selectPO.ProceedToPurchase();

            var expectedAfterModify = new List<string[]>
            {
                new string[] { accesorioNombre1 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedAfterModify));

            //
            _createPO.FillCompraForm(nombre, apellidos, direccion, telefono, metodoPago);
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            //
            var expectedDetailItems = new List<string[]>
            {
                new string[] { accesorioNombre1, "1", precioUnitarioFinal, precioUnitarioFinal }
            };
            Assert.True(_detailPO.CheckCompraDetail(direccion, precioUnitarioFinal));
            Assert.True(_detailPO.CheckAccesorioRowExists(accesorioNombre1));
            Assert.True(_detailPO.CheckPurchasedAccesorios(expectedDetailItems));
        }
    }
}