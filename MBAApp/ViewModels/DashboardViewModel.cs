namespace MBAApp.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    public DashboardViewModel(INavigationService navigationService)
        : base(navigationService)
    {
        Title = "Dashboard";
    }

    public override async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        await ExecuteAsync(async () =>
        {
            // Tu lógica de carga
            await Task.Delay(1000); // Simula carga

            // Cargar datos...

        }, showLoading: true);
    }
}