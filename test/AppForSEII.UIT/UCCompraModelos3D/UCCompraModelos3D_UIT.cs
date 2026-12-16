using AppForSEII.UIT.Shared;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.UCCompraModelos3D
{
    public class UCCompraModelos3D_UIT : UC_UIT
    {
        private SelectModelos3DParaComprar_PO _selectPO;
        private CreateCompraModelo3D_PO _createPO;
        private DetailCompraModelo3D_PO _detailPO;

        private const int modeloId1 = 1;
        private const string modeloNombre1 = "Robot articulado";
        private const string modeloCat1 = "Personajes";
        private const string modeloFmt1 = "OBJ";
        private const decimal modeloPrecio1 = 15.00m;

        private const string modeloNombre2 = "Dragon de fuego";
        private const string modeloCat2 = "Personajes";
        private const string modeloFmt2 = "STL";
        private const decimal modeloPrecio2 = 25.50m;

        private const string modeloNombre3 = "Jarron moderno";
        private const string modeloCat3 = "Decoracion";
        private const string modeloFmt3 = "TresMF";
        private const decimal modeloPrecio3 = 8.00m;
        
        private const int modeloId4 = 4;
        private const string modeloNombre4 = "Lampara";

        private const string clienteEmailRegistrado = "cliente.modelos@uclm.es";

        public UCCompraModelos3D_UIT(ITestOutputHelper output) : base(output)
        {
            _selectPO = new SelectModelos3DParaComprar_PO(_driver, _output);
            _createPO = new CreateCompraModelo3D_PO(_driver, _output);
            _detailPO = new DetailCompraModelo3D_PO(_driver, _output);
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

        private void Precondition_NavegarAComprarModelos3D()
        {
            LoginConById("elena@uclm.es", "Password1234%");

            bool EstoyEnSeleccion() =>
            _driver.Url.Contains("selectmodelos3dparacomprar", StringComparison.OrdinalIgnoreCase);

            for (int intento = 0; intento < 3 && !EstoyEnSeleccion(); intento++)
            {
                Initial_step_opening_the_web_page();
                Thread.Sleep(1500);
                _selectPO.ClickElementByIdSafe(By.Id("CreateCompraModelo3D"));

                var waitUrl = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
                waitUrl.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                try
                {
                waitUrl.Until(d => d.Url.Contains("selectmodelos3dparacomprar", StringComparison.OrdinalIgnoreCase));
                }
                catch (WebDriverTimeoutException)
                {
                }
            }

            if (!EstoyEnSeleccion())
            {
                _driver.Navigate().GoToUrl(_URI + "compramodelos3d/selectmodelos3dparacomprar");
            }

            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
            try
            {
                wait.Until(d => d.FindElement(By.Id("TableOfModelos")).Displayed);
            }
            catch (WebDriverTimeoutException)
            {
                _selectPO.ClickElementByIdSafe(By.Id("searchModelos"));
                wait.Until(d => d.FindElement(By.Id("TableOfModelos")).Displayed);
            }
        }

        [Theory]
        [InlineData("Tarjeta de Crédito")]
        [InlineData("PayPal")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP1_FlujoBasico_CompraCorrecta(string metodoPago)
        {
            Precondition_NavegarAComprarModelos3D();

            string nombre = "Alejandro";
            string apellidos = "Escribano Palomares";
            string direccion = "Calle Carmelitas 2";
            string descripcion = "Compra para proyecto 3D";
            decimal total2Lic = modeloPrecio1 * 2;
            string totalStr = $"{total2Lic:0.00} €";

            _selectPO.AddModeloToCart(modeloNombre1);
            _selectPO.ProceedToPurchase();

            _createPO.SetCantidadLicencias(modeloId1, 2);
            Assert.Contains(totalStr, _createPO.GetTotalPrice());

            _createPO.FillCompraForm(nombre, apellidos, clienteEmailRegistrado, direccion, metodoPago, descripcion);
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_detailPO.CheckCompraDetail($"{nombre} {apellidos}", clienteEmailRegistrado, direccion, metodoPago, totalStr));
            Assert.True(_detailPO.CheckModeloRowExists(modeloNombre1));
        }

        [Theory]
        [InlineData("Robot", "", modeloNombre1, modeloCat1, modeloFmt1, 15.00)]
        [InlineData("", "Decoracion", modeloNombre3, modeloCat3, modeloFmt3, 8.00)]
        [InlineData("Dragon", "Personajes", modeloNombre2, modeloCat2, modeloFmt2, 25.50)]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP2_FlujoAlternativo_FiltrarModelosConResultados(
            string filtroNombre, string filtroCategoria,
            string expectedNombre, string expectedCategoria, string expectedFormato, decimal expectedPrecio)
        {
            Precondition_NavegarAComprarModelos3D();
            var expectedRows = new List<string[]>
            {
                new string[] { expectedNombre, expectedCategoria, expectedFormato, $"{expectedPrecio:0.00} €" }
            };

            _selectPO.SearchModelos(filtroNombre, filtroCategoria);

            if (string.IsNullOrEmpty(filtroNombre) && filtroCategoria == "Decoracion")
            {
                expectedRows = new List<string[]>
                {
                    new string[] { modeloNombre3, modeloCat3, modeloFmt3, $"{modeloPrecio3:0.00} €" },
                    new string[] { modeloNombre4, "Decoracion", "STL", $"{12.00m:0.00} €" }
                };
            }

            Assert.True(_selectPO.CheckListOfModelos(expectedRows));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP3_FlujoAlternativo_FiltrarModelosSinResultadosYCaducados()
        {
            Precondition_NavegarAComprarModelos3D();

            _selectPO.SearchModelos("Modelo antiguo", "");

            Assert.True(_selectPO.CheckNoModelosMessage("No existen modelos 3D disponibles con los criterios seleccionados."));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP4_FlujoAlternativo_CarritoVacioYQuitarModelo()
        {
            Precondition_NavegarAComprarModelos3D();

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());

            _selectPO.AddModeloToCart(modeloNombre1);
            Assert.True(_selectPO.IsProceedButtonEnabled());
            Assert.Contains($"{modeloPrecio1:0.00} €", _selectPO.GetTotalCartPrice());

            _selectPO.RemoveModeloFromCart(modeloNombre1);

            Assert.True(_selectPO.CheckEmptyCartMessage());
            Assert.False(_selectPO.IsProceedButtonEnabled());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP5_FlujoAlternativo_ModificarModelosSeleccionados()
        {
            Precondition_NavegarAComprarModelos3D();
            _selectPO.AddModeloToCart(modeloNombre1);
            _selectPO.AddModeloToCart(modeloNombre2);
            _selectPO.ProceedToPurchase();

            var expectedBefore = new List<string[]>
            {
                new string[] { modeloNombre1 },
                new string[] { modeloNombre2 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedBefore));

            _createPO.PressModifyModelos();
            _selectPO.RemoveModeloFromCart(modeloNombre2);
            _selectPO.ProceedToPurchase();

            var expectedAfter = new List<string[]>
            {
                new string[] { modeloNombre1 }
            };
            Assert.True(_createPO.CheckCompraItems(expectedAfter));
        }

        [Theory]
        [InlineData("", "Escribano", clienteEmailRegistrado, "Calle Carmelitas 2")]
        [InlineData("Alejandro", "", clienteEmailRegistrado, "Calle Carmelitas 2")]
        [InlineData("Alejandro", "Escribano", "", "Calle Carmelitas 2")]
        [InlineData("Alejandro", "Escribano", clienteEmailRegistrado, "")]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP6_FlujoAlternativo_CamposObligatoriosVacios(
            string nombre, string apellidos, string correo, string direccion)
        {
            Precondition_NavegarAComprarModelos3D();
            _selectPO.AddModeloToCart(modeloNombre1);
            _selectPO.ProceedToPurchase();

            _createPO.FillCompraForm(nombre, apellidos, correo, direccion, "PayPal");
            _createPO.PressSubmit();

            Assert.True(_createPO.CheckValidationError());
            Assert.False(_createPO.IsDialogOpen());
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP7_FlujoAlternativo_AvisoLicenciaProximaACaducar()
        {
            Precondition_NavegarAComprarModelos3D();
            _selectPO.AddModeloToCart(modeloNombre4);
            _selectPO.ProceedToPurchase();

            Assert.True(_createPO.CheckAvisoLicenciaVisible(modeloId4));
        }

        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP8_FlujoAlternativo_NombreClienteInvalido()
        {
            Precondition_NavegarAComprarModelos3D();
            _selectPO.AddModeloToCart(modeloNombre1);
            _selectPO.ProceedToPurchase();

            _createPO.FillCompraForm("Cliente", "Escribano", clienteEmailRegistrado, "Calle Carmelitas 2", "Tarjeta de Crédito");
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_createPO.CheckApiErrorMessage("¡Error! Cliente no es un nombre válido"));
        }
        [Fact]
        [Trait("LevelTesting", "Funcional Testing")]
        public void UC2_CP9_FlujoAlternativo_ComprarModelos3D()
        {
            Precondition_NavegarAComprarModelos3D();
            string nombre = "Alejandro";
            string apellidos = "Escribano Palomares";
            string direccion = "Calle Carmelitas 2";
            string descripcion = "Compra para proyecto 3D";
            string metodoPago =  "Tarjeta de Crédito";

            _selectPO.SearchModelos("", "Decoracion");
            var inputCategoriaModelo = new List<String[]>
            {
                new string[] {modeloNombre3, modeloCat3, modeloFmt3, $"{modeloPrecio3:0.00} €"},
                new string[] {modeloNombre4, "Decoracion", "STL", $"{12.00m:0.00} €"}
            };

            Assert.True(_selectPO.CheckListOfModelos(inputCategoriaModelo));

            _selectPO.AddModeloToCart(modeloNombre3);
            Assert.Contains($"{modeloPrecio3:0.00} €", _selectPO.GetTotalCartPrice());

            _selectPO.SearchModelos("Dragon", "");
            var porNombre = new List<string[]>
            {
                new string[] {modeloNombre2, modeloCat2, modeloFmt2, $"{modeloPrecio2:0.00} €"}
            };
            Assert.True(_selectPO.CheckListOfModelos(porNombre));

            _selectPO.AddModeloToCart(modeloNombre2);
            decimal totalDosModelos = modeloPrecio3 + modeloPrecio2;
            Assert.Contains($"{totalDosModelos:0.00} €",_selectPO.GetTotalCartPrice());
            
            _selectPO.ProceedToPurchase();
            var dosModelos= new List<string[]>
            {
                new string[] {modeloNombre3},
                new string[] {modeloNombre2}
            };

            Assert.True(_createPO.CheckCompraItems(dosModelos));

            _createPO.PressModifyModelos();
            _selectPO.RemoveModeloFromCart(modeloNombre3);
            _selectPO.ProceedToPurchase();

            var unModelo = new List<string[]>{ new string[] {modeloNombre2}};
            Assert.True(_createPO.CheckCompraItems(unModelo));

            string total = $"{modeloPrecio2} €";

            Assert.Contains(total, _createPO.GetTotalPrice());

            _createPO.FillCompraForm(nombre, apellidos, clienteEmailRegistrado, direccion, metodoPago, descripcion );
            _createPO.PressSubmit();
            _createPO.ConfirmDialog();

            Assert.True(_detailPO.CheckCompraDetail($"{nombre} {apellidos}",clienteEmailRegistrado,direccion,metodoPago,total));
            Assert.True(_detailPO.CheckPurchasedModelos(unModelo));

        }
    }
}
