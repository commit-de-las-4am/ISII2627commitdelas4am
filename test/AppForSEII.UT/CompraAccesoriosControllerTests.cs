using AppForSEII.API.Controllers;
using AppForSEII.API.Data;
using AppForSEII.API.DTOs.AccesorioDTOs;
using AppForSEII.API.Models;
using AppForSEII.UT;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace AppForSEII.Tests.Controllers
{
    public class CompraAccesoriosControllerTests : AppForSEII4SqliteUT
    {
        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task PostCompraAccesorio_ConDatosValidos_DevuelveCreated()
        {
            int expectedStatusCode = 201;
            var fechaEsperada = DateTime.Now;

            var accesorio = new Accesorio(
                1,
                "Pintura Acrílica",
                CategoriaAccesorio.Repuestos,
                "Compatible FDM",
                5,
                10m
            );

            _context.Accesorios.Add(accesorio);
            await _context.SaveChangesAsync();

            var compraDTO = new CompraAccesorioCreateDTO
            {
                NombreCliente = "Pepe",
                ApellidosCliente = "Fernandez",
                DireccionEnvio = "Calle Falsa 123",
                NumeroTelefono = "123456789",
                MetodoPago = MetodoPago.TarjetaCredito,
                LineasCompra = new List<LineaCompraAccesorioCreateDTO>
                {
                    new LineaCompraAccesorioCreateDTO { AccesorioId = 1, Cantidad = 2 }
                }
            };

            var lineasEsperadas = new List<CompraAccesorioItemDTO>
            {
                new CompraAccesorioItemDTO("Pintura Acrílica", 2, 10m)
            };

            var compraEsperada = new CompraAccesorioDetailDTO(
                1,
                fechaEsperada,
                20m,
                "Calle Falsa 123",
                lineasEsperadas
            );

            var controller = new CompraAccesoriosController(_context);

            var result = await controller.PostCompraAccesorio(compraDTO);

            var actionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(expectedStatusCode, actionResult.StatusCode);

            var compraObtenida = Assert.IsType<CompraAccesorioDetailDTO>(actionResult.Value);
            Assert.Equal(compraEsperada, compraObtenida);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task PostCompraAccesorio_AccesorioNoExiste_DevuelveNotFound()
        {
            int expectedStatusCode = 404;
            var controller = new CompraAccesoriosController(_context);

            var compraDTO = new CompraAccesorioCreateDTO
            {
                NombreCliente = "Pepe",
                LineasCompra = new List<LineaCompraAccesorioCreateDTO>
                {
                    new LineaCompraAccesorioCreateDTO { AccesorioId = 99, Cantidad = 1 }
                }
            };

            var result = await controller.PostCompraAccesorio(compraDTO);

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.Equal(expectedStatusCode, notFoundResult.StatusCode);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task PostCompraAccesorio_SinStockSuficiente_DevuelveBadRequest()
        {
            int expectedStatusCode = 400;

            var accesorio = new Accesorio(
                1,
                "Pintura Acrílica",
                CategoriaAccesorio.Repuestos,
                "Compatible FDM",
                2,
                10m
            );

            _context.Accesorios.Add(accesorio);
            await _context.SaveChangesAsync();

            var controller = new CompraAccesoriosController(_context);

            var compraDTO = new CompraAccesorioCreateDTO
            {
                NombreCliente = "Pepe",
                LineasCompra = new List<LineaCompraAccesorioCreateDTO>
                {
                    new LineaCompraAccesorioCreateDTO { AccesorioId = 1, Cantidad = 5 }
                }
            };

            var result = await controller.PostCompraAccesorio(compraDTO);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Equal(expectedStatusCode, badRequestResult.StatusCode);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetCompraAccesorio_NoExiste_DevuelveNotFound()
        {
            int expectedStatusCode = 404;
            var controller = new CompraAccesoriosController(_context);

            var result = await controller.GetCompraAccesorio(999);

            var notFoundResult = Assert.IsType<NotFoundResult>(result);
            Assert.Equal(expectedStatusCode, notFoundResult.StatusCode);
        }

        [Fact]
        [Trait("LevelTesting", "Unit Testing")]
        public async Task GetCompraAccesorio_ConDatosValidos_DevuelveOk()
        {
            int expectedStatusCode = 200;
            var fechaCompra = new DateTime(2026, 12, 12, 10, 0, 0);

            var accesorio = new Accesorio(
                1,
                "Pintura Acrílica",
                CategoriaAccesorio.Repuestos,
                "Compatible FDM",
                10,
                10m
            );
            _context.Accesorios.Add(accesorio);

            var compra = new CompraAccesorios(
                1,
                fechaCompra,
                "Pepe",
                "Fernandez",
                "Calle Falsa 123",
                "123456789",
                20m,
                MetodoPago.TarjetaCredito
            );
            compra.Lineas.Add(new LineaCompraAccesorio(1, 2, 10m, compra, accesorio));

            _context.ComprasAccesorios.Add(compra);
            await _context.SaveChangesAsync();

            var lineasEsperadas = new List<CompraAccesorioItemDTO>
            {
                new CompraAccesorioItemDTO("Pintura Acrílica", 2, 10m)
            };

            var compraEsperada = new CompraAccesorioDetailDTO(
                1,
                fechaCompra,
                20m,
                "Calle Falsa 123",
                lineasEsperadas
            );

            var controller = new CompraAccesoriosController(_context);

            var result = await controller.GetCompraAccesorio(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(expectedStatusCode, okResult.StatusCode);

            var compraObtenida = Assert.IsType<CompraAccesorioDetailDTO>(okResult.Value);
            Assert.Equal(compraEsperada, compraObtenida);
        }
    }
}