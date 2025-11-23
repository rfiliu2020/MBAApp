using Microsoft.Maui.Controls;
namespace MBAApp.Controls;

public partial class CustomTabBar : Grid
{
    private Label _receiptIcon;
    private Label _dashboardIcon;
    private Label _locationIcon;

    public CustomTabBar()
    {
        InitializeComponent();

        _receiptIcon = this.FindByName<Label>("ReceiptIcon");
        _dashboardIcon = this.FindByName<Label>("DashboardIcon");
        _locationIcon = this.FindByName<Label>("LocationIcon");
    }

    private async void OnReceiptTapped(object sender, EventArgs e)
    {
        SetActiveTab("receipt");
        await Shell.Current.GoToAsync("//blindReceive");
    }

    private async void OnDashboardTapped(object sender, EventArgs e)
    {
        SetActiveTab("dashboard");
        await Shell.Current.GoToAsync("//dashboard");
    }

    private async void OnLocationTapped(object sender, EventArgs e)
    {
        SetActiveTab("location");
        await Shell.Current.GoToAsync("//location");
    }

    private void SetActiveTab(string tabName)
    {
        // Resetear todos
        _receiptIcon.Opacity = 0.5;
        _dashboardIcon.Opacity = 0.5;
        _locationIcon.Opacity = 0.5;

        // Activar el seleccionado
        switch (tabName)
        {
            case "receipt":
                _receiptIcon.Opacity = 1.0;
                break;
            case "dashboard":
                _dashboardIcon.Opacity = 1.0;
                break;
            case "location":
                _locationIcon.Opacity = 1.0;
                break;
        }
    }

    // Método público para actualizar desde fuera
    public void UpdateActiveTab(string route)
    {
        if (route.Contains("blindReceive"))
            SetActiveTab("receipt");
        else if (route.Contains("dashboard"))
            SetActiveTab("dashboard");
        else if (route.Contains("location"))
            SetActiveTab("location");
    }
}