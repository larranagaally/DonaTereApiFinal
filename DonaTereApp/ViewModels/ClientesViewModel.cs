using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Windows.Input;
using DoñaTere.Core.DTOs;
using DoñaTere.Core.Validators;
using DonaTereApp.Infrastructure;
using DonaTereApp.Services;

namespace DonaTereApp.ViewModels
{
    public class ClientesViewModel : ViewModelBase
    {
        private readonly ClientesService servicio = new();
        private readonly Action<string, object?> ir;
        private string mensaje = string.Empty;

        public ClientesViewModel(Action<string, object?> ir)
        {
            this.ir = ir;
            NuevoCommand = new RelayCommand(() => this.ir("ClienteForm", null));
            EditarCommand = new RelayCommand(cliente => this.ir("ClienteForm", cliente));
            EliminarCommand = new RelayCommand(x => _ = EliminarAsync(x as ClienteDTO));
        }

        public ObservableCollection<ClienteDTO> Clientes { get; } = new();

        public string Mensaje
        {
            get => mensaje;
            set => Set(ref mensaje, value);
        }

        public ICommand NuevoCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }

        private async Task EliminarAsync(ClienteDTO? dto)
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
                Clientes.Clear();
                foreach (var cliente in lista.OrderBy(c => c.Nombre))
                {
                    Clientes.Add(cliente);
                }

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }

    public class AgregarClienteViewModel : ViewModelBase
    {
        private readonly ClientesService servicio = new();
        private readonly Action<string, object?> ir;
        private readonly ClienteDTO? original;
        private string nombre = string.Empty;
        private string telefono = string.Empty;
        private string mensaje = string.Empty;

        public AgregarClienteViewModel(Action<string, object?> ir, ClienteDTO? cliente)
        {
            this.ir = ir;
            original = cliente;

            if (cliente is not null)
            {
                nombre = cliente.Nombre;
                telefono = cliente.Telefono ?? string.Empty;
            }

            Titulo = cliente is null ? "Nuevo cliente" : "Editar cliente";
            GuardarCommand = new RelayCommand(async () => await GuardarAsync());
            VolverCommand = new RelayCommand(() => this.ir("Clientes", null));
            DarDeBajaCommand = new RelayCommand(async () => await DarDeBajaAsync());
            EliminarCommand = new RelayCommand(async () => await EliminarAsync());
        }

        public string Titulo { get; }

        public string Nombre
        {
            get => nombre;
            set => Set(ref nombre, value);
        }

        public string Telefono
        {
            get => telefono;
            set => Set(ref telefono, value);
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
                ir("Clientes", null);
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
                ir("Clientes", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        private async Task GuardarAsync()
        {
            var dto = new ClienteCreateDTO { Nombre = Nombre.Trim(), Telefono = Telefono.Trim() };

            var validacion = new ClienteCreateValidator().IsValid(dto);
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

                ir("Clientes", null);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }
    }
}
