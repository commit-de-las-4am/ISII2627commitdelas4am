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
        [Fact]
        public async Task GetAccesoriosParaComprar_ConStock_DevuelveAccesoriosDisponibles()
        {
            var accesorioDisponible = new Accesorio(
                1,
                "Pintura Acrílica",
                CategoriaAccesorio.Repuestos,
                "Compatible FDM",
                5,
                10m
            );
            var accesorioSinStock = new Accesorio(
                2,
                "Boquilla 0.4mm",
                CategoriaAccesorio.Repuestos,
                "Universal",
                0,
                8m
            );

            _context.Accesorios.AddRange(accesorioDisponible, accesorioSinStock);
            await _context.SaveChangesAsync();

            var controller = new AccesoriosController(_context);

            var result = await controller.GetAccesoriosParaComprar();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var accesoriosObtenidos = Assert.IsAssignableFrom<IList<AccesorioParaComprarDTO>>(okResult.Value);

            var accesoriosEsperados = new List<AccesorioParaComprarDTO>
            {
                new AccesorioParaComprarDTO(1, "Pintura Acrílica", "Compatible FDM", 10m, 5)
            };

            Assert.Equal(accesoriosEsperados, accesoriosObtenidos);
        }

        [Fact]
        public async Task GetAccesoriosParaComprar_SinStockDisponible_DevuelveListaVacia()
        {
            var accesorioSinStock = new Accesorio(
                1,
                "Boquilla 0.4mm",
                CategoriaAccesorio.Repuestos,
                "Universal",
                0,
                8m
            );

            _context.Accesorios.Add(accesorioSinStock);
            await _context.SaveChangesAsync();

            var controller = new AccesoriosController(_context);

            var result = await controller.GetAccesoriosParaComprar();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var accesoriosObtenidos = Assert.IsAssignableFrom<IList<AccesorioParaComprarDTO>>(okResult.Value);

            Assert.Equal(new List<AccesorioParaComprarDTO>(), accesoriosObtenidos);
        }
    }
}