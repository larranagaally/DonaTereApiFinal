using DoñaTere.Core.DTOs;
using DonaTereApp.ViewModels;
using DonaTereApp.Views;
using Microsoft.Maui.Devices;

namespace DonaTereApp
{
    public partial class MainPage : ContentPage
    {
        private readonly Grid contenido;
        private readonly bool esMovil;

        public MainPage()
        {
            InitializeComponent();

            esMovil = DeviceInfo.Idiom == DeviceIdiom.Phone;
            if (esMovil)
            {
                VistaMovil.IsVisible = true;
                contenido = ContenidoMovil;
            }
            else
            {
                VistaEscritorio.IsVisible = true;
                contenido = ContenidoEscritorio;
            }

            Navegar(esMovil ? "MovilInicio" : "Inicio");
        }

        private async void Navegar(string destino, object? dato = null)
        {
            ContentView vista;

            switch (destino)
            {
                case "Inicio":
                case "MovilInicio":
                {
                    var vm = new InicioViewModel();
                    vista = esMovil ? new MovilInicioView { BindingContext = vm } : new InicioView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "MovilPedidos":
                {
                    var vm = new MovilPedidosViewModel(Navegar);
                    vista = new MovilPedidosView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "MovilDetalle":
                {
                    var vm = new MovilDetalleViewModel(Navegar, (PedidoDTO)dato!);
                    vista = new MovilDetalleView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "MovilProductos":
                {
                    var vm = new MovilDisponibilidadViewModel(Navegar);
                    vista = new MovilDisponibilidadView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "Pedidos":
                {
                    var vm = new PedidosViewModel(Navegar);
                    vista = new PedidosView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "PedidoNuevo":
                case "PedidoForm":
                {
                    var vm = new AgregarPedidoViewModel(Navegar, dato as PedidoDTO);
                    vista = new AgregarPedidoView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "Productos":
                {
                    var vm = new ProductosViewModel(Navegar);
                    vista = new ProductosView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "ProductoForm":
                {
                    var vm = new AgregarProductoViewModel(Navegar, (dato as ProductoItem)?.Dto);
                    vista = new AgregarProductosView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "Clientes":
                {
                    var vm = new ClientesViewModel(Navegar);
                    vista = new ClientesView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "ClienteForm":
                {
                    var vm = new AgregarClienteViewModel(Navegar, dato as ClienteDTO);
                    vista = new AgregarClienteView { BindingContext = vm };
                    break;
                }
                case "Categorias":
                {
                    var vm = new CategoriasViewModel(Navegar);
                    vista = new CategoriasView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                case "CategoriaForm":
                {
                    var vm = new AgregarCategoriaViewModel(Navegar, dato as CategoriaDTO);
                    vista = new CategoriaFormView { BindingContext = vm };
                    break;
                }
                case "Reportes":
                {
                    var vm = new ReportesViewModel();
                    vista = new ReportesView { BindingContext = vm };
                    await vm.CargarAsync();
                    break;
                }
                default:
                    return;
            }

            contenido.Children.Clear();
            contenido.Children.Add(vista);
        }

        private void OnNavClicked(object? sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: string destino })
            {
                Navegar(destino);
            }
        }
    }
}
