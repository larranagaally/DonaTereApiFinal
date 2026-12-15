using System.Collections.ObjectModel;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    // Pedidos del celular: se puede ver el día de hoy o el de mañana.
    public class MovilPedidosViewModel : ViewModelBase
    {
        private readonly PedidosService servicio = new();
        private readonly Action<string, object?> ir;
        private bool esManana;
        private string mensaje = string.Empty;

        public MovilPedidosViewModel(Action<string, object?> ir)
        {
            this.ir = ir;
            HoyCommand = new RelayCommand(async () => await CambiarDiaAsync(false));
            MananaCommand = new RelayCommand(async () => await CambiarDiaAsync(true));
            AbrirCommand = new RelayCommand(o => { if (o is PedidoItem item) this.ir("MovilDetalle", item.Dto); });
        }

        public string Titulo => esManana ? "Pedidos de mañana" : "Pedidos de hoy";
        public ObservableCollection<PedidoItem> Pedidos { get; } = new();

        public string Mensaje
        {
            get => mensaje;
            private set => Set(ref mensaje, value);
        }

        public ICommand HoyCommand { get; }
        public ICommand MananaCommand { get; }
        public ICommand AbrirCommand { get; }

        public async Task CargarAsync() => await CambiarDiaAsync(esManana);

        private async Task CambiarDiaAsync(bool manana)
        {
            esManana = manana;
            Notificar(nameof(Titulo));

            try
            {
                var dia = esManana ? DateTime.Today.AddDays(1) : DateTime.Today;
                var lista = await servicio.GetAll();

                Pedidos.Clear();
                foreach (var pedido in lista
                             .Where(p => p.FechaEntrega.Date == dia && p.Estado != "Cancelado")
                             .OrderBy(p => p.Id))
                {
                    Pedidos.Add(new PedidoItem(pedido));
                }

                Mensaje = Pedidos.Count == 0 ? "No hay pedidos para este día." : string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }

    // Detalle de un pedido en el celular: cliente, productos, total y estado de pago.
    public class MovilDetalleViewModel : ViewModelBase
    {
        private readonly PedidosService pedidos = new();
        private readonly ClientesService clientes = new();
        private readonly Action<string, object?> ir;
        private readonly int idPedido;
        private PedidoItem? pedido;
        private string nombreCliente = string.Empty;
        private string telefono = string.Empty;
        private string mensaje = string.Empty;

        public MovilDetalleViewModel(Action<string, object?> ir, PedidoDTO dto)
        {
            this.ir = ir;
            idPedido = dto.Id;
            VolverCommand = new RelayCommand(() => this.ir("MovilInicio", null));
            PagoCommand = new RelayCommand(async () => await CambiarPagoAsync());
            EntregadoCommand = new RelayCommand(async () => await MarcarEntregadoAsync());
        }

        public PedidoItem? Pedido
        {
            get => pedido;
            private set => Set(ref pedido, value);
        }

        public string NombreCliente
        {
            get => nombreCliente;
            private set => Set(ref nombreCliente, value);
        }

        public string Telefono
        {
            get => telefono;
            private set => Set(ref telefono, value);
        }

        public string Mensaje
        {
            get => mensaje;
            private set => Set(ref mensaje, value);
        }

        public string PagoBotonTexto => Pedido?.Dto.Pagado == true ? "Marcar como no pagado" : "Marcar como pagado";

        public ICommand VolverCommand { get; }
        public ICommand PagoCommand { get; }
        public ICommand EntregadoCommand { get; }

        public async Task CargarAsync()
        {
            try
            {
                var lista = await pedidos.GetAll();
                var dto = lista.FirstOrDefault(p => p.Id == idPedido);
                if (dto is null)
                {
                    Mensaje = "El pedido ya no existe.";
                    return;
                }

                Pedido = new PedidoItem(dto);

                // El teléfono no viene en el pedido, así que se toma del cliente.
                var listaClientes = await clientes.GetAll();
                var cliente = listaClientes.FirstOrDefault(c => c.Id == dto.IdCliente);
                NombreCliente = cliente?.Nombre ?? dto.ClienteNombre;
                Telefono = cliente?.Telefono ?? "Sin teléfono";
                Notificar(nameof(PagoBotonTexto));
                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task CambiarPagoAsync()
        {
            if (Pedido is null)
            {
                return;
            }

            if (Pedido.Estado == "Cancelado")
            {
                Mensaje = "Un pedido cancelado no se puede cobrar.";
                return;
            }

            try
            {
                await pedidos.UpdatePago(idPedido, !Pedido.Dto.Pagado);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task MarcarEntregadoAsync()
        {
            try
            {
                await pedidos.UpdateEstado(idPedido, "Entregado");
                await CargarAsync();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }

    // Consulta de disponibilidad del día: solo lectura en el celular.
    public class MovilDisponibilidadViewModel : ViewModelBase
    {
        private readonly ProductosService servicio = new();
        private string mensaje = string.Empty;

        public MovilDisponibilidadViewModel(Action<string, object?> ir)
        {
            VolverCommand = new RelayCommand(() => ir("MovilInicio", null));
        }

        public ObservableCollection<ProductoDTO> Productos { get; } = new();

        public string Mensaje
        {
            get => mensaje;
            private set => Set(ref mensaje, value);
        }

        public ICommand VolverCommand { get; }

        public async Task CargarAsync()
        {
            try
            {
                var lista = await servicio.GetAll();
                Productos.Clear();
                foreach (var producto in lista.OrderBy(p => p.CategoriaNombre).ThenBy(p => p.Nombre))
                {
                    Productos.Add(producto);
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
