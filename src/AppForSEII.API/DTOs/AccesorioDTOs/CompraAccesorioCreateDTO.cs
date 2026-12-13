using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using AppForSEII.API.Models;

namespace AppForSEII.API.DTOs.AccesorioDTOs
{
    public class CompraAccesorioCreateDTO
    {
        [Required]
        public string NombreCliente { get; set; } = string.Empty;

        [Required]
        public string ApellidosCliente { get; set; } = string.Empty;

        [Required]
        public string DireccionEnvio { get; set; } = string.Empty;

        [Required]
        public string NumeroTelefono { get; set; } = string.Empty;

        [Required]
        public MetodoPago MetodoPago { get; set; }

        [Required]
        public List<LineaCompraAccesorioCreateDTO> LineasCompra { get; set; } = new List<LineaCompraAccesorioCreateDTO>();

        public override bool Equals(object? obj)
        {
            return obj is CompraAccesorioCreateDTO dto &&
                   NombreCliente == dto.NombreCliente &&
                   ApellidosCliente == dto.ApellidosCliente &&
                   DireccionEnvio == dto.DireccionEnvio &&
                   NumeroTelefono == dto.NumeroTelefono &&
                   MetodoPago == dto.MetodoPago &&
                   LineasCompra != null &&
                   dto.LineasCompra != null &&
                   LineasCompra.SequenceEqual(dto.LineasCompra);
        }

        public override int GetHashCode() =>
            HashCode.Combine(NombreCliente, ApellidosCliente, DireccionEnvio, NumeroTelefono, MetodoPago);
    }

    public class LineaCompraAccesorioCreateDTO
    {
        [Required]
        public int AccesorioId { get; set; }

        [Required]
        public int Cantidad { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is LineaCompraAccesorioCreateDTO dto &&
                   AccesorioId == dto.AccesorioId &&
                   Cantidad == dto.Cantidad;
        }

        public override int GetHashCode() => HashCode.Combine(AccesorioId, Cantidad);
    }
}