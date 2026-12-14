using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ComprarModelos3DStateContainer
    {
        public CompraModelo3DCreateDTO Compra { get; private set; } = new CompraModelo3DCreateDTO
        {
            MetodoPago = MetodoPago.TarjetaCredito
        };

        private readonly Dictionary<int, Modelo3DParaCompraDTO> _modelosInfo = new();

        public double GetSubtotal(LineaCompraModelo3DCreateDTO linea)
        {
            if (!_modelosInfo.TryGetValue(linea.Modelo3DId, out var modelo))
            {
                return 0;
            }

            return modelo.Precio * linea.CantidadLicencias;
        }

        public double PrecioTotal => Compra.LineasCompra.Sum(GetSubtotal);

        public Modelo3DParaCompraDTO? GetModeloInfo(int modeloId) =>
            _modelosInfo.TryGetValue(modeloId, out var modelo) ? modelo : null;

        public void AddModelo3DToCompra(Modelo3DParaCompraDTO modelo)
        {
            _modelosInfo[modelo.Id] = modelo;

            var existente = Compra.LineasCompra.FirstOrDefault(l => l.Modelo3DId == modelo.Id);
            if (existente == null)
            {
                Compra.LineasCompra.Add(new LineaCompraModelo3DCreateDTO
                {
                    Modelo3DId = modelo.Id,
                    CantidadLicencias = 1
                });
            }
        }

        public void RemoveLineaCompra(LineaCompraModelo3DCreateDTO linea)
        {
            Compra.LineasCompra.Remove(linea);
        }

        public void ClearCart()
        {
            Compra.LineasCompra.Clear();
            _modelosInfo.Clear();
        }

        public void CompraProcessed()
        {
            Compra = new CompraModelo3DCreateDTO
            {
                MetodoPago = MetodoPago.TarjetaCredito
            };
            _modelosInfo.Clear();
        }
    }
}
