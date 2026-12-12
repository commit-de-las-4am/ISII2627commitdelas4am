using AppForSEII.API.Data;
using AppForSEII.API.DTOs.AccesorioDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompraAccesoriosController : ControllerBase
    {
        private protected readonly ApplicationDbContext _context;

        public CompraAccesoriosController(ApplicationDbContext context)
        {
            _context = context;
        }

        //Get
        [HttpGet]
        [Route("GetCompraAccesorio/{id}")]
        [ProducesResponseType(typeof(CompraAccesorioDetailDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetCompraAccesorio(int id)
        {
            var compra = await _context.ComprasAccesorios
                .Include(c => c.Lineas)
                    .ThenInclude(l => l.Accesorio) 
                .Where(c => c.Id == id)
                .Select(c => new CompraAccesorioDetailDTO(
                    c.Id,
                    c.FechaCompra,
                    c.PrecioTotal,
                    c.DireccionEnvio,
                    c.Lineas.Select(l => new CompraAccesorioItemDTO(
                        l.Accesorio.Nombre,
                        l.Cantidad,
                        l.PrecioUnitario
                    )).ToList()
                ))
                .FirstOrDefaultAsync();

            if (compra == null)
            {
                return NotFound();
            }

            return Ok(compra);
        }

        //Post
        [HttpPost]
        [ProducesResponseType(typeof(CompraAccesorioDetailDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CompraAccesorioDetailDTO>> PostCompraAccesorio(CompraAccesorioCreateDTO compraDTO)
        {
            var nuevaCompra = new CompraAccesorios(
                0,
                DateTime.Now,
                compraDTO.NombreCliente,
                compraDTO.ApellidosCliente,
                compraDTO.DireccionEnvio,
                compraDTO.NumeroTelefono,
                0m,
                compraDTO.MetodoPago
            );

            decimal precioTotal = 0;

            foreach (var lineaDTO in compraDTO.LineasCompra)
            {
                var accesorio = await _context.Accesorios.FindAsync(lineaDTO.AccesorioId);

                if (accesorio == null)
                {
                    return NotFound($"El accesorio con ID {lineaDTO.AccesorioId} no existe.");
                }

                if (accesorio.CantidadDisponible < lineaDTO.Cantidad)
                {
                    return BadRequest($"No hay stock suficiente para el accesorio: {accesorio.Nombre}");
                }

                var linea = new LineaCompraAccesorio(
                    0,
                    lineaDTO.Cantidad,
                    accesorio.Precio,
                    nuevaCompra,
                    accesorio
                );

                precioTotal += (linea.Cantidad * linea.PrecioUnitario);
                accesorio.CantidadDisponible -= linea.Cantidad;

                nuevaCompra.Lineas.Add(linea);
            }

            nuevaCompra.PrecioTotal = precioTotal;

            _context.ComprasAccesorios.Add(nuevaCompra);
            await _context.SaveChangesAsync();

            var compraRetornoDTO = new CompraAccesorioDetailDTO(
                nuevaCompra.Id,
                nuevaCompra.FechaCompra,
                nuevaCompra.PrecioTotal,
                nuevaCompra.DireccionEnvio,
                nuevaCompra.Lineas.Select(l => new CompraAccesorioItemDTO(
                    l.Accesorio.Nombre,
                    l.Cantidad,
                    l.PrecioUnitario
                )).ToList()
            );

            return CreatedAtAction("GetCompraAccesorio", new { id = nuevaCompra.Id }, compraRetornoDTO);
        }
    }
}