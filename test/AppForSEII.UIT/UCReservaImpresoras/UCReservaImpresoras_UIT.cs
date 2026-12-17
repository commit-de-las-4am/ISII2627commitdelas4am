using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCReservaImpresoras
{
    public class UCReservaImpresoras_UIT : UC_UIT
    {
        private SelectImpresorasForReserva_PO _selectPO;
        private CreateReservaImpresora_PO _createPO;
        private DetailReservaImpresora_PO _detailPO;

        private const int impresoraId1 = 1;
        private const string impresoraNombre1 = "Creality Ender 3";
        private const string impresoraModelo1 = "V2";
        private const string impresoraTipo1 = "Filamento";
        private const string impresoraDesc1 = "Impresora FDM para filamento PLA/PETG";
        private const decimal impresoraKwh1 = 0.20m;
        private const decimal impresoraReserva1 = 10.00m;
        private const int impresoraId = 2;

        private const string impresoraNombre2 = "Anycubic Photon Mono";
        private const string impresoraModelo2 = "4K";
        private const string impresoraTipo2 = "Resina";
        private const string impresoraDesc2 = "Impresora MSLA de alta resolución en resina";
        private const decimal impresoraKwh2 = 0.50m;
        private const decimal impresoraReserva2 = 15.00m; 
        private const int impresoraId2 = 2;
        

        private const string impresoraNombre3 = "Formlabs Form 3";
        private const string impresoraModelo3 = "Plus";
        private const string impresoraTipo3 = "Polimero";
        private const string impresoraDesc3 = "Impresora industrial de polímero avanzado";
        private const decimal impresoraKwh3 = 0.25m;
        private const decimal impresoraReserva3 = 30.00m;

        public UCReservaImpresoras_UIT(ITestOutputHelper output) : base(output)
        {
            _selectPO = new SelectImpresorasForReserva_PO(_driver, _output);
            _createPO = new CreateReservaImpresora_PO(_driver, _output);
            _detailPO = new DetailReservaImpresora_PO(_driver, _output);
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

        private void Precondition_NavegarAReservarImpresoras()
        {
            LoginConById("elena@uclm.es", "Password1234%");
            Initial_step_opening_the_web_page();
            _selectPO.ClickElementByIdSafe(By.Id("CreateReservaImpresora"));
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            try
            {
                wait.Until(d => d.Url.Contains("selectimpresorasforreserva", StringComparison.OrdinalIgnoreCase));
            }
            catch (WebDriverTimeoutException)
            {
                _driver.Navigate().GoToUrl(_URI + "reservaimpresoras/selectimpresorasforreserva");
            }

            try
            {
                wait.Until(d => d.FindElement(By.Id("TableOfImpresoras")).Displayed);
            }
            catch (WebDriverTimeoutException)
            {
                _selectPO.ClickElementByIdSafe(By.Id("searchImpresoras"));
                wait.Until(d => d.FindElement(By.Id("TableOfImpresoras")).Displayed);
            }
        }
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP1_FlujoBasico_ReservaCorrecta()
        {
            Precondition_NavegarAReservarImpresoras();

            string nombreCliente = "Juan";
            string apellidosCliente = "Perez";
            string direccionFacturacion = "Calle Mayor 10, Albacete";
            string telefono = "600123456";
            string metodoPago = "Tarjeta de Crédito";

            decimal subtotal2Horas = impresoraReserva1 + (2 * impresoraKwh1); // 10.40
            string kwhStr = $"{impresoraKwh1:0.00} €";
            string reservaStr = $"{impresoraReserva1:0.00} €";
            string subtotalStr = $"{subtotal2Horas:0.00} €";

            var expectedCreateItems = new List<string[]>
            {
                new string[] { impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, kwhStr, reservaStr}
            };

            var expectedDetailItems = new List<string[]>
            {
                new string[] { impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, "2 horas", kwhStr, reservaStr, subtotalStr}
            };

            _selectPO.AddImpresoraToCart(impresoraNombre1);
            _selectPO.ProceedToReserve();

            Assert.True(_createPO.CheckReservaItems(expectedCreateItems));
            _createPO.SelectTiempoReserva(impresoraId1, "2 horas");
            Assert.Contains(subtotalStr, _createPO.GetTotalPrice());

            _createPO.FillReservaForm(nombreCliente, apellidosCliente, direccionFacturacion, telefono, metodoPago);
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_detailPO.CheckReservaDetail($"{nombreCliente} {apellidosCliente}", direccionFacturacion, telefono, metodoPago, subtotalStr));
            Assert.True(_detailPO.CheckImpresoraRowExists(impresoraNombre1));
            Assert.True(_detailPO.CheckReservedImpresoras(expectedDetailItems));
        }

        [Theory]
        [InlineData("Ender", "", impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, 0.20, 10.00)]
        [InlineData("", "Resina", impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, 0.50, 15.00)]
        [InlineData("Formlabs", "Polimero", impresoraNombre3, impresoraModelo3, impresoraTipo3, impresoraDesc3, 0.25, 30.00)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP2_FlujoAlternativo_FiltrarImpresorasConResultados(
            string filtroNombre, string filtroTipo,
            string expectedNombre, string expectedModelo, string expectedTipo, string expectedDesc,
            decimal expectedKwh, decimal expectedReserva)
        {
            Precondition_NavegarAReservarImpresoras();
            var expectedRows = new List<string[]>
            {
                new string[] { expectedNombre, expectedModelo, expectedTipo, expectedDesc, $"{expectedKwh:0.00} €", $"{expectedReserva:0.00} €" }
            };

            _selectPO.SearchImpresoras(filtroNombre, filtroTipo);

            Assert.True(_selectPO.CheckListOfImpresoras(expectedRows));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP3_FlujoAlternativo_FiltrarImpresorasSinResultados()
        {
            Precondition_NavegarAReservarImpresoras();

            _selectPO.SearchImpresoras("ImpresoraInexistenteXYZ", "");

            Assert.True(_selectPO.CheckNoImpresorasMessage("No se encontraron impresoras 3D disponibles con los criterios seleccionados."));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP4_FlujoAlternativo_CarritoVacioYQuitarImpresora()
        {
            Precondition_NavegarAReservarImpresoras();

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());

            _selectPO.AddImpresoraToCart(impresoraNombre1);
            Assert.True(_selectPO.IsProceedButtonEnabled());
            decimal total1Hora = impresoraReserva1 + impresoraKwh1; // 10.20
            Assert.Contains($"{total1Hora:0.00} €", _selectPO.GetTotalCartPrice());

            _selectPO.RemoveImpresoraFromCart(impresoraNombre1);

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP5_FlujoAlternativo_ModificarImpresorasSeleccionadas()
        {
            Precondition_NavegarAReservarImpresoras();
            _selectPO.AddImpresoraToCart(impresoraNombre1);
            _selectPO.AddImpresoraToCart(impresoraNombre2);
            _selectPO.ProceedToReserve();

            var expectedBeforeModify = new List<string[]>
            {
                new string[] { impresoraNombre1 },
                new string[] { impresoraNombre2 }
            };
            Assert.True(_createPO.CheckReservaItems(expectedBeforeModify));

            _createPO.PressModifyImpresoras();
            _selectPO.RemoveImpresoraFromCart(impresoraNombre2);
            _selectPO.ProceedToReserve();

            var expectedAfterModify = new List<string[]>
            {
                new string[] { impresoraNombre1 }
            };
            Assert.True(_createPO.CheckReservaItems(expectedAfterModify));
        }

        [Theory]
        [InlineData("", "Perez", "Calle Mayor 10", "600123456")]
        [InlineData("Juan", "", "Calle Mayor 10", "600123456")]
        [InlineData("Juan", "Perez", "", "600123456")]
        [InlineData("Juan", "Perez", "Calle Mayor 10", "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP6_FlujoAlternativo_CamposObligatoriosVacios(
            string nombre, string apellidos, string direccion, string telefono)
        {
            Precondition_NavegarAReservarImpresoras();
            _selectPO.AddImpresoraToCart(impresoraNombre1);
            _selectPO.ProceedToReserve();

            _createPO.FillReservaForm(nombre, apellidos, direccion, telefono, "PayPal");
            _createPO.PressSubmit();

            Assert.True(_createPO.CheckValidationError());
            Assert.False(_createPO.IsDialogOpen());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP7_FlujoAlternativo_CancelarConfirmacionReserva()
        {
            Precondition_NavegarAReservarImpresoras();
            _selectPO.AddImpresoraToCart(impresoraNombre1);
            _selectPO.ProceedToReserve();

            _createPO.FillReservaForm("Juan", "Perez", "Calle Mayor 10", "600123456", "Bizum");
            _createPO.PressSubmit();
            _createPO.WaitForDialogOpen();
            Assert.True(_createPO.IsDialogOpen());

            _createPO.CancelDialog();
            Assert.False(_createPO.IsDialogOpen());
            Assert.Contains("createreserva", _driver.Url, StringComparison.OrdinalIgnoreCase);
        }
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC3_CP8_BF_AF22_AF72_FiltrarAnadirEliminarYReservar()
        {
            Precondition_NavegarAReservarImpresoras();

            string nombreCliente = "Juan";
            string apellidosCliente = "Perez";
            string direccionFacturacion = "Calle Mayor 10, Albacete";
            string telefono = "600123456";
            string metodoPago = "Tarjeta de Crédito";

            decimal subtotal2Horas = impresoraReserva2 + (2 * impresoraKwh2); // 16.00
            string kwhStr = $"{impresoraKwh2:0.00} €";
            string reservaStr = $"{impresoraReserva2:0.00} €";
            string subtotalStr = $"{subtotal2Horas:0.00} €";

            var expectedFiltroNombre = new List<string[]>
            {
                new string[] { impresoraNombre1, impresoraModelo1, impresoraTipo1, impresoraDesc1, $"{impresoraKwh1:0.00} €", $"{impresoraReserva1:0.00} €" }
            };

            var expectedFiltroTipo = new List<string[]>
            {
                new string[] { impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, kwhStr, reservaStr }
            };

            var expectedBeforeModify = new List<string[]>
            {
                new string[] { impresoraNombre1 },
                new string[] { impresoraNombre2 }
            };

            var expectedCreateItems = new List<string[]>
            {
                new string[] { impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, kwhStr, reservaStr }
            };

            var expectedDetailItems = new List<string[]>
            {
                new string[] { impresoraNombre2, impresoraModelo2, impresoraTipo2, impresoraDesc2, "2 horas", kwhStr, reservaStr, subtotalStr }
            };

            _selectPO.SearchImpresoras("Ender", "");
            Assert.True(_selectPO.CheckListOfImpresoras(expectedFiltroNombre));

            _selectPO.AddImpresoraToCart(impresoraNombre1);
            _selectPO.SearchImpresoras("", impresoraTipo2);
            Assert.True(_selectPO.CheckListOfImpresoras(expectedFiltroTipo));

            _selectPO.AddImpresoraToCart(impresoraNombre2);
            _selectPO.ProceedToReserve();
            Assert.True(_createPO.CheckReservaItems(expectedBeforeModify));
            _createPO.PressModifyImpresoras();

            _selectPO.RemoveImpresoraFromCart(impresoraNombre1);
            _selectPO.ProceedToReserve();

            Assert.True(_createPO.CheckReservaItems(expectedCreateItems));
            _createPO.SelectTiempoReserva(impresoraId2, "2 horas");
            Assert.Contains(subtotalStr, _createPO.GetTotalPrice());

            _createPO.FillReservaForm(nombreCliente, apellidosCliente, direccionFacturacion, telefono, metodoPago);
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_detailPO.CheckReservaDetail($"{nombreCliente} {apellidosCliente}", direccionFacturacion, telefono, metodoPago, subtotalStr));
            Assert.True(_detailPO.CheckImpresoraRowExists(impresoraNombre2));
            Assert.True(_detailPO.CheckReservedImpresoras(expectedDetailItems));
        }

    

    }
}




