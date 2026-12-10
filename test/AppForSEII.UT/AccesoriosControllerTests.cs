using AppForSEII.API.Controllers;
using AppForSEII.API.DTOs.AccesorioDTOs;
using AppForSEII.API.Models;
using AppForSEII.UT;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.Tests.Controllers
{
    public class AccesoriosControllerTests : AppForSEII4SqliteUT
    {
        public AccesoriosControllerTests()
        {
            var accesorios = new List<Accesorio>
            {
                new Accesorio(1, "Pintura Acrílica", CategoriaAccesorio.Repuestos, "Compatible FDM", 5, 10m),
                new Accesorio(2, "Boquilla Latón 0.4mm", CategoriaAccesorio.Boquillas, "Creality Ender 3", 10, 4.50m),
                new Accesorio(3, "Base Magnética PEI", CategoriaAccesorio.BasesImpresion, "Prusa MK3S", 3, 24.99m),
                new Accesorio(4, "Boquilla Sin Stock", CategoriaAccesorio.Boquillas, "Universal", 0, 8m)
            };

            _context.Accesorios.AddRange(accesorios);
            _context.SaveChanges();
        }

        public static IEnumerable<object?[]> TestCasesFor_GetAccesoriosParaComprar()
        {
            var pintura = new AccesorioParaComprarDTO(1, "Pintura Acrílica", CategoriaAccesorio.Repuestos, "Compatible FDM", 10m, 5);
            var boquilla = new AccesorioParaComprarDTO(2, "Boquilla Latón 0.4mm", CategoriaAccesorio.Boquillas, "Creality Ender 3", 4.50m, 10);
            var basePei = new AccesorioParaComprarDTO(3, "Base Magnética PEI", CategoriaAccesorio.BasesImpresion, "Prusa MK3S", 24.99m, 3);

            var sinFiltros = new List<AccesorioParaComprarDTO> { basePei, boquilla, pintura };
            var filtroNombre = new List<AccesorioParaComprarDTO> { pintura };
            var filtroCategoria = new List<AccesorioParaComprarDTO> { boquilla };
            var filtroNombreYCategoria = new List<AccesorioParaComprarDTO> { boquilla };

            return new List<object?[]>
            {
                new object?[] { null, null, sinFiltros },
                new object?[] { "Pintura", null, filtroNombre },
                new object?[] { null, CategoriaAccesorio.Boquillas, filtroCategoria },
                new object?[] { "Boquilla", CategoriaAccesorio.Boquillas, filtroNombreYCategoria }
            };
        }

        [Theory]
        [Trait("LevelTesting", "Unit Testing")]
        [MemberData(nameof(TestCasesFor_GetAccesoriosParaComprar))]
        public async Task GetAccesoriosParaComprar_Filtros_test(string? nombre, CategoriaAccesorio? categoria, List<AccesorioParaComprarDTO> accesoriosEsperados)
        {
            var controller = new AccesoriosController(_context);

            var result = await controller.GetAccesoriosParaComprar(nombre, categoria);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var accesoriosObtenidos = Assert.IsAssignableFrom<IList<AccesorioParaComprarDTO>>(okResult.Value);
            Assert.Equal(accesoriosEsperados, accesoriosObtenidos);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetAccesoriosParaComprar_SinResultados_DevuelveListaVacia()
        {
            var controller = new AccesoriosController(_context);

            var result = await controller.GetAccesoriosParaComprar("AccesorioInexistente", null);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var accesoriosObtenidos = Assert.IsAssignableFrom<IList<AccesorioParaComprarDTO>>(okResult.Value);
            Assert.Empty(accesoriosObtenidos);
        }
    }
}