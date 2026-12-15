using DonaTereApp.ViewModels;

namespace DonaTereApp.Views;

public partial class ProductosView : ContentView
{
    public ProductosView()
    {
        InitializeComponent();
    }

    // Al cambiar la casilla "Disponible hoy" se guarda el cambio en la API.
    private void OnDisponibleChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox { BindingContext: ProductoItem item }
            && BindingContext is ProductosViewModel vm
            && item.Disponible != e.Value)
        {
            _ = vm.CambiarDisponibilidadAsync(item, e.Value);
        }
    }
}
