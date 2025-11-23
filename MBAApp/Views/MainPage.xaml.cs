namespace MBAApp.Views;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}
    private async void OnExamplesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Ejemplos", "Aquí podrías navegar a más ejemplos", "OK");
    }
}