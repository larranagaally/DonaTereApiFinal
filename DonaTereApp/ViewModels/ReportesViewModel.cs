using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    // Pedido pendiente del día con su resumen de productos.
    public class PendienteItem
    {
        public PendienteItem(ReportePedidoPendienteDTO dto)
        {
            Cliente = dto.Cliente;
            Resumen = string.Join(", ", dto.Detalles.Select(d => $"{d.Cantidad} × {d.Producto}"));
        }

        public string Cliente { get; }
        public string Resumen { get; }
    }

    // Piezas totales que hay que preparar de un producto en el día.
    public record ProduccionItem(string NombreProducto, int Piezas);

    public class ReportesViewModel : ViewModelBase
    {
        private readonly PedidosService servicio = new();
        private DateTime fechaCocina = DateTime.Today.AddDays(1);
        private bool esQueCocinar = true;
        private bool esMasPedidos;
        private bool esVentasMes;
        private int anio = DateTime.Today.Year;
        private int mes = DateTime.Today.Month;
        private decimal ventasMes;
        private string mensaje = string.Empty;

        public ReportesViewModel()
        {
            VerQueCocinarCommand = new RelayCommand(async () => await MostrarQueCocinarAsync());
            VerMasPedidosCommand = new RelayCommand(async () => await MostrarMasPedidosAsync());
            VerVentasMesCommand = new RelayCommand(async () => await MostrarVentasMesAsync());
            MesAnteriorCommand = new RelayCommand(async () => await CambiarMesAsync(-1));
            MesSiguienteCommand = new RelayCommand(async () => await CambiarMesAsync(1));
        }

        public ObservableCollection<PendienteItem> Pendientes { get; } = new();
        public ObservableCollection<ProduccionItem> Produccion { get; } = new();
        public ObservableCollection<ReporteProductoMasPedidoDTO> MasPedidos { get; } = new();

        public DateTime FechaCocina
        {
            get => fechaCocina;
            set
            {
                if (Set(ref fechaCocina, value))
                {
                    _ = CargarQueCocinarAsync();
                }
            }
        }

        public bool EsQueCocinar
        {
            get => esQueCocinar;
            private set => Set(ref esQueCocinar, value);
        }

        public bool EsMasPedidos
        {
            get => esMasPedidos;
            private set => Set(ref esMasPedidos, value);
        }

        public bool EsVentasMes
        {
            get => esVentasMes;
            private set => Set(ref esVentasMes, value);
        }

        public decimal VentasMes
        {
            get => ventasMes;
            private set => Set(ref ventasMes, value);
        }

        public string MesTexto => new DateTime(anio, mes, 1).ToString("MMMM yyyy", new CultureInfo("es-MX"));

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand VerQueCocinarCommand { get; }
        public ICommand VerMasPedidosCommand { get; }
        public ICommand VerVentasMesCommand { get; }
        public ICommand MesAnteriorCommand { get; }
        public ICommand MesSiguienteCommand { get; }

        public Task CargarAsync() => MostrarQueCocinarAsync();

        private async Task MostrarQueCocinarAsync()
        {
            EsQueCocinar = true;
            EsMasPedidos = false;
            EsVentasMes = false;
            await CargarQueCocinarAsync();
        }

        private async Task MostrarMasPedidosAsync()
        {
            EsQueCocinar = false;
            EsMasPedidos = true;
            EsVentasMes = false;

            try
            {
                var lista = await servicio.GetProductosMasPedidos();
                MasPedidos.Clear();
                foreach (var producto in lista)
                {
                    MasPedidos.Add(producto);
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task MostrarVentasMesAsync()
        {
            EsQueCocinar = false;
            EsMasPedidos = false;
            EsVentasMes = true;
            await CargarVentasAsync();
        }

        private async Task CambiarMesAsync(int meses)
        {
            var nuevo = new DateTime(anio, mes, 1).AddMonths(meses);
            anio = nuevo.Year;
            mes = nuevo.Month;
            Notificar(nameof(MesTexto));
            await CargarVentasAsync();
        }

        private async Task CargarQueCocinarAsync()
        {
            try
            {
                var pendientes = await servicio.GetPendientes(FechaCocina);

                Pendientes.Clear();
                foreach (var pedido in pendientes)
                {
                    Pendientes.Add(new PendienteItem(pedido));
                }

                Produccion.Clear();
                var porProducto = pendientes
                    .SelectMany(p => p.Detalles)
                    .GroupBy(d => d.Producto)
                    .OrderBy(g => g.Key);
                foreach (var grupo in porProducto)
                {
                    Produccion.Add(new ProduccionItem(grupo.Key, grupo.Sum(d => d.Cantidad)));
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task CargarVentasAsync()
        {
            try
            {
                var resumen = await servicio.GetVentasMes(anio, mes);
                VentasMes = resumen?.TotalVentas ?? 0;
                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
