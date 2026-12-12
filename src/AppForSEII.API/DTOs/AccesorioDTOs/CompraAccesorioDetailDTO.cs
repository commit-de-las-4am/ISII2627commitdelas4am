using System;
using System.Collections.Generic;
using System.Linq;

namespace AppForSEII.API.DTOs.AccesorioDTOs
{
    public class CompraAccesorioDetailDTO
    {
        public CompraAccesorioDetailDTO(int id, DateTime fechaCompra, decimal precioTotal, string direccionEnvio, IList<CompraAccesorioItemDTO> lineasCompra)
        {
            Id = id;
            FechaCompra = fechaCompra;
            PrecioTotal = precioTotal;
            DireccionEnvio = direccionEnvio;
            LineasCompra = lineasCompra;
        }
        
        public int Id { get; set; }
        public DateTime FechaCompra { get; set; }
        public decimal PrecioTotal { get; set; }
        public string DireccionEnvio { get; set; }
        public IList<CompraAccesorioItemDTO> LineasCompra { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is CompraAccesorioDetailDTO dto &&
                   Id == dto.Id &&
                   (FechaCompra - dto.FechaCompra).Duration() < TimeSpan.FromMinutes(1) &&
                   PrecioTotal == dto.PrecioTotal &&
                   DireccionEnvio == dto.DireccionEnvio &&
                   LineasCompra != null &&
                   dto.LineasCompra != null &&
                   LineasCompra.SequenceEqual(dto.LineasCompra);
        }

        public override int GetHashCode() => HashCode.Combine(Id, PrecioTotal, DireccionEnvio);
    }
}