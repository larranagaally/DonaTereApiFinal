using System.Collections.ObjectModel;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DoñaTere.Core.Validators;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    // Fila de la lista de pedidos con los textos que muestra la vista.
    public class PedidoItem
    {
        public PedidoItem(PedidoDTO dto)
        {
            Dto = dto;
        }

        public PedidoDTO Dto { get; }
        public int Id => Dto.Id;
        public string NombreCliente => Dto.ClienteNombre;
        public DateTime FechaEntrega => Dto.FechaEntrega;
        public decimal Total => Dto.Total;
        public string Estado => Dto.Estado;
        public string PagoTexto => Dto.Estado == "Cancelado" ? "—" : (Dto.Pagado ? "Pagado" : "Pendiente");

        public string ResumenProductos =>
            string.Join(", ", Dto.Detalle.Select(d => $"{d.Cantidad} × {d.ProductoNombre}"));
    }

    public class PedidosViewModel : ViewModelBase
    {
        private readonly PedidosService servicio = new();
        private readonly Action<string, object?> ir;
        private PedidoItem? pedidoSeleccionado;
        private string mensaje = string.Empty;

        public PedidosViewModel(Action<string, object?> ir)
        {
            this.ir = ir;
            NuevoCommand = new RelayCommand(() => this.ir("PedidoNuevo", null));
            EditarCommand = new RelayCommand(() => EditarPedido());
            PagoCommand = new RelayCommand(async () => await CambiarPagoAsync());
            EntregadoCommand = new RelayCommand(async () => await CambiarEstadoAsync("Entregado"));
            CancelarCommand = new RelayCommand(async () => await CambiarEstadoAsync("Cancelado"));
        }

        public ObservableCollection<PedidoItem> Pedidos { get; } = new();

        public PedidoItem? PedidoSeleccionado
        {
            get => pedidoSeleccionado;
            set
            {
                if (Set(ref pedidoSeleccionado, value))
                {
                    Notificar(nameof(PagoBotonTexto));
                }
            }
        }

        public string PagoBotonTexto =>
            PedidoSeleccionado?.Dto.Pagado == true ? "Marcar como no pagado" : "Marcar como pagado";

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand PagoCommand { get; }
        public ICommand EntregadoCommand { get; }
        public ICommand CancelarCommand { get; }

        public async Task CargarAsync()
        {
            try
            {
                var lista = await servicio.GetAll();
                Pedidos.Clear();
                foreach (var pedido in lista.OrderBy(p => p.FechaEntrega).ThenBy(p => p.Id))
                {
                    Pedidos.Add(new PedidoItem(pedido));
                }

                PedidoSeleccionado = null;
                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private void EditarPedido()
        {
            var pedido = PedidoSeleccionado;
            if (pedido is null)
            {
                Mensaje = "Seleccione un pedido.";
                return;
            }

            if (pedido.Estado != "Pendiente")
            {
                Mensaje = "Solo se pueden editar pedidos pendientes.";
                return;
            }

            ir("PedidoForm", pedido.Dto);
        }

        private async Task CambiarPagoAsync()
        {
            var pedido = PedidoSeleccionado;
            if (pedido is null)
            {
                Mensaje = "Seleccione un pedido.";
                return;
            }

            if (pedido.Estado == "Cancelado")
            {
                Mensaje = "Un pedido cancelado no se puede cobrar.";
                return;
            }

            try
            {
                await servicio.UpdatePago(pedido.Id, !pedido.Dto.Pagado);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task CambiarEstadoAsync(string estado)
        {
            var pedido = PedidoSeleccionado;
            if (pedido is null)
            {
                Mensaje = "Seleccione un pedido.";
                return;
            }

            try
            {
                await servicio.UpdateEstado(pedido.Id, estado);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }

    // Línea del formulario de pedido: un producto disponible y la cantidad elegida.
    public class LineaPedido : ViewModelBase
    {
        private readonly Action alCambiar;
        private int cantidad;

        public LineaPedido(ProductoDTO producto, Action alCambiar)
        {
            Producto = producto;
            this.alCambiar = alCambiar;
            MasCommand = new RelayCommand(() => Cantidad++);
            MenosCommand = new RelayCommand(() =>
            {
                if (Cantidad > 0)
                {
                    Cantidad--;
                }
            });
        }

        public ProductoDTO Producto { get; }

        public int Cantidad
        {
            get => cantidad;
            set
            {
                if (Set(ref cantidad, value))
                {
                    alCambiar();
                }
            }
        }

        public ICommand MasCommand { get; }
        public ICommand MenosCommand { get; }
    }

    public class AgregarPedidoViewModel : ViewModelBase
    {
        private readonly PedidosService pedidos = new();
        private readonly ClientesService clientes = new();
        private readonly ProductosService productos = new();
        private readonly Action<string, object?> ir;
        private readonly PedidoDTO? original;
        private ClienteDTO? clienteSeleccionado;
        private DateTime fechaEntrega = DateTime.Today.AddDays(1);
        private decimal total;
        private string mensaje = string.Empty;

        public AgregarPedidoViewModel(Action<string, object?> ir, PedidoDTO? pedido)
        {
            this.ir = ir;
            original = pedido;
            Titulo = pedido is null ? "Nuevo pedido" : "Editar pedido";
            GuardarCommand = new RelayCommand(async () => await GuardarAsync());
            VolverCommand = new RelayCommand(() => this.ir("Pedidos", null));
        }

        public string Titulo { get; }
        public ObservableCollection<ClienteDTO> Clientes { get; } = new();
        public ObservableCollection<LineaPedido> Lineas { get; } = new();

        // Un pedido solo puede entregarse a partir de mañana.
        public DateTime FechaMinima => DateTime.Today.AddDays(1);

        public ClienteDTO? ClienteSeleccionado
        {
            get => clienteSeleccionado;
            set => Set(ref clienteSeleccionado, value);
        }

        public DateTime FechaEntrega
        {
            get => fechaEntrega;
            set => Set(ref fechaEntrega, value);
        }

        public decimal Total
        {
            get => total;
            private set => Set(ref total, value);
        }

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand GuardarCommand { get; }
        public ICommand VolverCommand { get; }

        public async Task CargarAsync()
        {
            try
            {
                var listaClientes = await clientes.GetAll();
                Clientes.Clear();
                foreach (var cliente in listaClientes.OrderBy(c => c.Nombre))
                {
                    Clientes.Add(cliente);
                }

                // Solo se ofrecen los productos marcados como disponibles hoy.
                var listaProductos = await productos.GetAll();
                Lineas.Clear();
                foreach (var producto in listaProductos
                             .Where(p => p.Disponible)
                             .OrderBy(p => p.CategoriaNombre)
                             .ThenBy(p => p.Nombre))
                {
                    Lineas.Add(new LineaPedido(producto, Recalcular));
                }

                // Al editar, se precargan el cliente, la fecha y las cantidades del pedido.
                if (original is not null)
                {
                    ClienteSeleccionado = Clientes.FirstOrDefault(c => c.Id == original.IdCliente);
                    FechaEntrega = original.FechaEntrega;
                    foreach (var detalle in original.Detalle)
                    {
                        var linea = Lineas.FirstOrDefault(l => l.Producto.Id == detalle.IdProducto);
                        if (linea is not null)
                        {
                            linea.Cantidad = detalle.Cantidad;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private void Recalcular()
        {
            Total = Lineas.Sum(l => l.Producto.Precio * l.Cantidad);
        }

        private async Task GuardarAsync()
        {
            Mensaje = string.Empty;

            if (ClienteSeleccionado is null)
            {
                Mensaje = "Seleccione el cliente.";
                return;
            }

            var dto = new PedidoCreateDTO
            {
                IdCliente = ClienteSeleccionado.Id,
                FechaEntrega = FechaEntrega.Date,
                Detalles = Lineas
                    .Where(l => l.Cantidad > 0)
                    .Select(l => new PedidoDetalleCreateDTO { IdProducto = l.Producto.Id, Cantidad = l.Cantidad })
                    .ToList()
            };

            var validacion = new PedidoCreateValidator().IsValid(dto);
            if (!validacion.IsValid)
            {
                Mensaje = string.Join("\n", validacion.Error);
                return;
            }

            try
            {
                if (original is null)
                {
                    await pedidos.Create(dto);
                }
                else
                {
                    await pedidos.Update(original.Id, dto);
                }

                ir("Pedidos", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
