using AppForSEII.Web.API;

namespace AppForSEII.Web
{
    public class ReservaImpresorasStateContainer
    {
        public ReservaImpresoraCreateDTO Reserva { get; private set; } = new ReservaImpresoraCreateDTO();

        private readonly Dictionary<int, ImpresoraParaReservaDTO> _impresorasInfo = new();

        public static int GetHoras(TiempoReserva tiempo) => tiempo switch
        {
            TiempoReserva.UnaHora => 1,
            TiempoReserva.DosHoras => 2,
            TiempoReserva.TresHoras => 3,
            TiempoReserva.CuatroHoras => 4,
            TiempoReserva.CincoHoras => 5,
            TiempoReserva.UnDia => 24,
            TiempoReserva.DosDias => 48,
            _ => 1
        };

        public static string GetTiempoReservaLabel(TiempoReserva tiempo) => tiempo switch
        {
            TiempoReserva.UnaHora => "1 hora",
            TiempoReserva.DosHoras => "2 horas",
            TiempoReserva.TresHoras => "3 horas",
            TiempoReserva.CuatroHoras => "4 horas",
            TiempoReserva.CincoHoras => "5 horas",
            TiempoReserva.UnDia => "1 día",
            TiempoReserva.DosDias => "2 días",
            _ => "No definido"
        };

        public double GetSubtotal(LineaReservaCreateDTO linea)
        {
            if (!_impresorasInfo.TryGetValue(linea.ImpresoraId, out var imp))
            {
                return 0;
            }

            return imp.PrecioReserva + (GetHoras(linea.TiempoReserva) * imp.PrecioKilovatioHora);
        }

        public double PrecioTotal => Reserva.LineasReserva.Sum(GetSubtotal);

        public ImpresoraParaReservaDTO? GetImpresoraInfo(int impresoraId) =>
            _impresorasInfo.TryGetValue(impresoraId, out var imp) ? imp : null;

        public void AddImpresoraToReserva(ImpresoraParaReservaDTO impresora)
        {
            _impresorasInfo[impresora.Id] = impresora;

            if (!Reserva.LineasReserva.Any(l => l.ImpresoraId == impresora.Id))
            {
                Reserva.LineasReserva.Add(new LineaReservaCreateDTO
                {
                    ImpresoraId = impresora.Id,
                    TiempoReserva = TiempoReserva.UnaHora
                });
            }
        }

        public void UpdateTiempoReserva(LineaReservaCreateDTO linea, TiempoReserva nuevoTiempo)
        {
            if (nuevoTiempo != TiempoReserva.NoDefinido)
            {
                linea.TiempoReserva = nuevoTiempo;
            }
        }

        public void RemoveLineaReserva(LineaReservaCreateDTO linea)
        {
            Reserva.LineasReserva.Remove(linea);
        }

        public void ClearCart()
        {
            Reserva.LineasReserva.Clear();
            _impresorasInfo.Clear();
        }

        public void ReservaProcessed()
        {
            Reserva = new ReservaImpresoraCreateDTO();
            _impresorasInfo.Clear();
        }
    }
}
