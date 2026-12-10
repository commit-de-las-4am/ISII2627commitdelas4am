using System;

namespace AppForSEII.API.DTOs.AccesorioDTOs
{
    public class CompraAccesorioItemDTO
    {
        public CompraAccesorioItemDTO(string nombreAccesorio, int cantidad, decimal precioUnitario)
        {
            NombreAccesorio = nombreAccesorio;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }
        public string NombreAccesorio { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is CompraAccesorioItemDTO dto &&
                   NombreAccesorio == dto.NombreAccesorio &&
                   Cantidad == dto.Cantidad &&
                   PrecioUnitario == dto.PrecioUnitario;
        }

        public override int GetHashCode() => HashCode.Combine(NombreAccesorio, Cantidad, PrecioUnitario);
    }
}