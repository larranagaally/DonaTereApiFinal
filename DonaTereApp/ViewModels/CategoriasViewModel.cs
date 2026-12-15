using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DoñaTere.Core.Validators;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    public class CategoriasViewModel : ViewModelBase
    {
        private readonly CategoriasService servicio = new();
        private readonly Action<string, object?> ir;
        private string mensaje = string.Empty;

        public CategoriasViewModel(Action<string, object?> ir)
        {
            this.ir = ir;
            NuevoCommand = new RelayCommand(() => this.ir("CategoriaForm", null));
            EditarCommand = new RelayCommand(categoria => this.ir("CategoriaForm", categoria));
            EliminarCommand = new RelayCommand(x => _ = EliminarAsync(x as CategoriaDTO));
        }

        public ObservableCollection<CategoriaDTO> Categorias { get; } = new();

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        private async Task EliminarAsync(CategoriaDTO? dto)
        {
            if (dto is null)
            {
                return;
            }

            var page = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (page is null || !await page.DisplayAlertAsync("Eliminar", $"¿Seguro que quiere eliminar a {dto.Nombre}? Esta acción no se puede deshacer.", "Sí", "No"))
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
                Categorias.Clear();
                foreach (var categoria in lista.OrderBy(c => c.Nombre))
                {
                    Categorias.Add(categoria);
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }

    public class AgregarCategoriaViewModel : ViewModelBase
    {
        private readonly CategoriasService servicio = new();
        private readonly Action<string, object?> ir;
        private readonly CategoriaDTO? original;
        private string nombre = string.Empty;
        private string mensaje = string.Empty;

        public AgregarCategoriaViewModel(Action<string, object?> ir, CategoriaDTO? categoria)
        {
            this.ir = ir;
            original = categoria;

            if (categoria is not null)
            {
                nombre = categoria.Nombre;
            }

            Titulo = categoria is null ? "Nueva categoría" : "Editar categoría";
            GuardarCommand = new RelayCommand(async () => await GuardarAsync());
            VolverCommand = new RelayCommand(() => this.ir("Categorias", null));
            DarDeBajaCommand = new RelayCommand(async () => await DarDeBajaAsync());
            EliminarCommand = new RelayCommand(async () => await EliminarAsync());
        }

        public string Titulo { get; }

        public string Nombre
        {
            get => nombre;
            set => Set(ref nombre, value);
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
                await servicio.Delete(original.Id);
                ir("Categorias", null);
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
                await servicio.SetActivo(original.Id, false);
                ir("Categorias", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task GuardarAsync()
        {
            var dto = new CategoriaCreateDTO { Nombre = Nombre.Trim() };

            var validacion = new CategoriaCreateValidator().IsValid(dto);
            if (!validacion.IsValid)
            {
                Mensaje = string.Join("\n", validacion.Error);
                return;
            }

            try
            {
                if (original is null)
                {
                    await servicio.Create(dto);
                }
                else
                {
                    await servicio.Update(original.Id, dto);
                }

                ir("Categorias", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
