using AppForSEII.API.Data;
using AppForSEII.API.DTOs.AccesorioDTOs;
using AppForSEII.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppForSEII.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccesoriosController : ControllerBase
    {
        private protected readonly ApplicationDbContext _context;

        public AccesoriosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("GetAccesoriosParaComprar")]
        [ProducesResponseType(typeof(IList<AccesorioParaComprarDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult> GetAccesoriosParaComprar(string? nombre, CategoriaAccesorio? categoria)
        {
            var accesorios = await _context.Accesorios
                .Where(a => a.CantidadDisponible > 0
                            && (nombre == null || a.Nombre.Contains(nombre))
                            && (categoria == null || a.Categoria == categoria))
                .OrderBy(a => a.Nombre)
                .Select(a => new AccesorioParaComprarDTO(
                    a.Id,
                    a.Nombre,
                    a.Categoria,
                    a.Compatibilidad,
                    a.Precio,
                    a.CantidadDisponible
                ))
                .ToListAsync();

            return Ok(accesorios);
        }
    }
}