using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Globalization;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DoñaTere.Core.Validators;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    public class ProductoItem : ViewModelBase
    {
        private bool disponible;

        public ProductoItem(ProductoDTO dto)
        {
            Dto = dto;
            disponible = dto.Disponible;
        }

        public ProductoDTO Dto { get; }
        public string Nombre => Dto.Nombre;
        public decimal Precio => Dto.Precio;

        public bool Disponible
        {
            get => disponible;
            set => Set(ref disponible, value);
        }
    }

    // Grupo de productos de una misma categoría (tamales, pastelitos, bebidas...).
    public class GrupoProductos : List<ProductoItem>
    {
        public GrupoProductos(string nombre, IEnumerable<ProductoItem> productos) : base(productos)
        {
            Nombre = nombre;
        }

        public string Nombre { get; }
    }

    public class ProductosViewModel : ViewModelBase
    {
        private readonly ProductosService servicio = new();
        private readonly Action<string, object?> ir;
        private string mensaje = string.Empty;

        public ProductosViewModel(Action<string, object?> ir)
        {
            this.ir = ir;
            NuevoCommand = new RelayCommand(() => this.ir("ProductoForm", null));
            EditarCommand = new RelayCommand(item => this.ir("ProductoForm", item));
            EliminarCommand = new RelayCommand(x => _ = EliminarAsync((x as ProductoItem)?.Dto));
        }

        public ObservableCollection<GrupoProductos> Grupos { get; } = new();

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        private async Task EliminarAsync(ProductoDTO? dto)
        {
            if (dto is null)
            {
                return;
            }

            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is null || !await page.DisplayAlertAsync("Eliminar", $"¿Seguro que quiere eliminar {dto.Nombre}? Esta acción no se puede deshacer.", "Sí", "No"))
            {
                return;
            }

            try
            {
                await servicio.Delete(dto.Id);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        public async Task CargarAsync()
        {
            try
            {
                var lista = await servicio.GetAll();
                Grupos.Clear();
                foreach (var grupo in lista.GroupBy(p => p.CategoriaNombre).OrderBy(g => g.Key))
                {
                    Grupos.Add(new GrupoProductos(
                        grupo.Key,
                        grupo.OrderBy(p => p.Nombre).Select(p => new ProductoItem(p))));
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        public async Task CambiarDisponibilidadAsync(ProductoItem item, bool disponible)
        {
            try
            {
                await servicio.CambiarDisponibilidad(item.Dto.Id, disponible);
                item.Disponible = disponible;
                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                // Se devuelve la casilla a su valor anterior.
                item.Notificar(nameof(ProductoItem.Disponible));
                Mensaje = ex.Message;
            }
        }
    }

    public class AgregarProductoViewModel : ViewModelBase
    {
        private readonly ProductosService productos = new();
        private readonly CategoriasService categorias = new();
        private readonly Action<string, object?> ir;
        private readonly ProductoDTO? original;
        private string nombre = string.Empty;
        private string precioTexto = string.Empty;
        private CategoriaDTO? categoriaSeleccionada;
        private bool disponible = true;
        private string mensaje = string.Empty;

        public AgregarProductoViewModel(Action<string, object?> ir, ProductoDTO? producto)
        {
            this.ir = ir;
            original = producto;

            if (producto is not null)
            {
                nombre = producto.Nombre;
                precioTexto = producto.Precio.ToString(CultureInfo.CurrentCulture);
                disponible = producto.Disponible;
            }

            Titulo = producto is null ? "Nuevo producto" : "Editar producto";
            GuardarCommand = new RelayCommand(async () => await GuardarAsync());
            VolverCommand = new RelayCommand(() => this.ir("Productos", null));
            DarDeBajaCommand = new RelayCommand(async () => await DarDeBajaAsync());
            EliminarCommand = new RelayCommand(async () => await EliminarAsync());
        }

        public string Titulo { get; }
        public ObservableCollection<CategoriaDTO> Categorias { get; } = new();

        public string Nombre
        {
            get => nombre;
            set => Set(ref nombre, value);
        }

        public string PrecioTexto
        {
            get => precioTexto;
            set => Set(ref precioTexto, value);
        }

        public CategoriaDTO? CategoriaSeleccionada
        {
            get => categoriaSeleccionada;
            set => Set(ref categoriaSeleccionada, value);
        }

        public bool Disponible
        {
            get => disponible;
            set => Set(ref disponible, value);
        }

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand GuardarCommand { get; }
        public ICommand VolverCommand { get; }
        public ICommand DarDeBajaCommand { get; }
        public ICommand EliminarCommand { get; }
        public bool EsEdicion => original is not null;

        public async Task CargarAsync()
        {
            try
            {
                var lista = await categorias.GetAll();
                Categorias.Clear();
                foreach (var categoria in lista.OrderBy(c => c.Nombre))
                {
                    Categorias.Add(categoria);
                }

                if (original is not null)
                {
                    CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == original.IdCategoria);
                }
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task EliminarAsync()
        {
            if (original is null)
            {
                return;
            }

            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is null || !await page.DisplayAlertAsync("Eliminar", "¿Seguro que quiere eliminar este registro? Esta acción no se puede deshacer.", "Sí", "No"))
            {
                return;
            }

            try
            {
                await productos.Delete(original.Id);
                ir("Productos", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task DarDeBajaAsync()
        {
            if (original is null)
            {
                return;
            }

            try
            {
                await productos.SetActivo(original.Id, false);
                ir("Productos", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task GuardarAsync()
        {
            // Si el precio no es un número, TryParse deja 0 y la validación de Core lo rechaza.
            decimal.TryParse(PrecioTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out var precio);

            var dto = new ProductoCreateDTO
            {
                Nombre = Nombre.Trim(),
                Precio = precio,
                Disponible = Disponible,
                IdCategoria = CategoriaSeleccionada?.Id ?? 0
            };

            var validacion = new ProductoCreateValidator().IsValid(dto);
            if (!validacion.IsValid)
            {
                Mensaje = string.Join("\n", validacion.Error);
                return;
            }

            try
            {
                if (original is null)
                {
                    await productos.Create(dto);
                }
                else
                {
                    await productos.Update(original.Id, dto);
                }

                ir("Productos", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
