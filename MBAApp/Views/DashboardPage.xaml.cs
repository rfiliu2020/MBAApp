namespace MBAApp.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Controlar el menú lateral
    private void OnMenuClicked(object sender, EventArgs e)
    {
        Shell.Current.FlyoutIsPresented = !Shell.Current.FlyoutIsPresented;
    }

    // Navegación desde accesos rápidos
    private async void OnNuevaVentaClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Nueva Venta", "Próximamente: Módulo de ventas", "OK");
        // Navegar a la página de ventas cuando esté lista
        // await Shell.Current.GoToAsync("//ventas");
    }

    private async void OnNuevoClienteClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//clientes");
    }

    private async void OnInventarioClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//inventario");
    }

    private async void OnReportesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//reportes");
    }

    // Opcional: Actualizar datos al aparecer la página
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Aquí puedes cargar datos dinámicos del dashboard
        await _viewModel.InitializeAsync();
    }
       

    private void OnImprimirClicked(object sender, TappedEventArgs e)
    {

    }

    private void OnFoliosClicked(object sender, TappedEventArgs e)
    {
    }

    private void OnSalirClicked(object sender, TappedEventArgs e)
    {
    }
}