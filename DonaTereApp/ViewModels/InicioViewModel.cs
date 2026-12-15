using System.Collections.ObjectModel;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    // Resumen del día: pedidos de hoy, pendientes, ventas del mes y próximas entregas.
    public class InicioViewModel : ViewModelBase
    {
        private readonly PedidosService servicio = new();
        private int pedidosHoy;
        private int pendientes;
        private decimal ventasMes;
        private string mensaje = string.Empty;

        public string FechaHoy => DateTime.Today.ToString("dddd, dd 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("es-MX"));

        public int PedidosHoy
        {
            get => pedidosHoy;
            private set => Set(ref pedidosHoy, value);
        }

        public int Pendientes
        {
            get => pendientes;
            private set => Set(ref pendientes, value);
        }

        public decimal VentasMes
        {
            get => ventasMes;
            private set => Set(ref ventasMes, value);
        }

        public string MesTexto => DateTime.Today.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-MX"));

        public string Mensaje
        {
            get => mensaje;
            private set => Set(ref mensaje, value);
        }

        // Entregas de los próximos 7 días que todavía no están canceladas.
        public ObservableCollection<PedidoItem> Proximas { get; } = new();

        public async Task CargarAsync()
        {
            try
            {
                var lista = await servicio.GetAll();
                var hoy = DateTime.Today;
                var activos = lista.Where(p => p.Estado != "Cancelado").ToList();

                PedidosHoy = activos.Count(p => p.FechaEntrega.Date == hoy);
                Pendientes = lista.Count(p => p.Estado == "Pendiente");

                Proximas.Clear();
                foreach (var pedido in activos
                             .Where(p => p.FechaEntrega.Date >= hoy && p.FechaEntrega.Date <= hoy.AddDays(7))
                             .OrderBy(p => p.FechaEntrega)
                             .ThenBy(p => p.Id))
                {
                    Proximas.Add(new PedidoItem(pedido));
                }

                var ventas = await servicio.GetVentasMes(hoy.Year, hoy.Month);
                VentasMes = ventas?.TotalVentas ?? 0;
                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
