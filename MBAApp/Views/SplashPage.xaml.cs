using System.Threading.Tasks;

namespace MBAApp.Views;

public partial class SplashPage : ContentPage
{
    private System.Timers.Timer? _carouselTimer;
    private int _currentIndex = 0;

    public ObservableCollection<ImageSource> Images { get; set; }

    public SplashPage()
	{
		InitializeComponent();


        // Lista de imágenes del almacén
        Images =
        [
            ImageSource.FromFile("warehouse_1.png"),
            ImageSource.FromFile("warehouse_2.png"),
            ImageSource.FromFile("warehouse_3.png"),
            ImageSource.FromFile("warehouse_4.png"),
            ImageSource.FromFile("warehouse_5.png"),
            ImageSource.FromFile("warehouse_6.png"),
            ImageSource.FromFile("warehouse_7.png")
        ];

        BindingContext = this;       
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Esperar a que el elemento tenga dimensiones
        await Task.Delay(100);

        // Validar que el logo esté listo
        if (LogoBorder != null && LogoBorder.Width > 0)
        {
            // Animar logo inicial
            LogoBorder.Scale = 0;
            await LogoBorder.ScaleTo(1.1, 300, Easing.SpringOut);
            await LogoBorder.ScaleTo(1, 100);
        }

        // Simular carga con progreso
        await AnimateLoadingProgress();

        // Ocultar loading y mostrar carrusel
        await TransitionToCarousel();

        // Iniciar auto-scroll del carrusel
        StartCarouselAutoScroll();
    }

    private async Task AnimateLoadingProgress()
    {
        // Simular carga de 0% a 100%
        for (int i = 0; i <= 100; i += 5)
        {
            double width = 250 * (i / 100.0);

            // Animar la barra de progreso
            await ProgressBar.LayoutTo(new Rect(0, 0, width, 6), 50, Easing.Linear);

            // Actualizar porcentaje
            LoadingPercentage.Text = $"{i}%";

            // Pequeña pausa
            await Task.Delay(30); // Total: ~600ms de carga
        }

        // Pequeña pausa adicional
        await Task.Delay(300);
    }

    private async Task TransitionToCarousel()
    {
        // Fade out del loading screen
        await Task.WhenAll(
            LoadingScreen.FadeTo(0, 500),
            LogoBorder.ScaleTo(0.8, 500, Easing.CubicIn)
        );

        LoadingScreen.IsVisible = false;

        // Mostrar carrusel y contenido
        CarouselContainer.IsVisible = true;
        ContentOverlay.IsVisible = true;

        // Fade in del carrusel y contenido
        await Task.WhenAll(
            CarouselContainer.FadeTo(1, 800, Easing.CubicOut),
            ContentOverlay.FadeTo(1, 800, Easing.CubicOut)
        );
    }

    private void StartCarouselAutoScroll()
    {
        _carouselTimer = new System.Timers.Timer(3000); // Cambiar cada 3 segundos
        _carouselTimer.Elapsed += (s, e) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    if (ImageCarousel != null && Images != null && Images.Count > 0)
                    {
                        _currentIndex = (_currentIndex + 1) % Images.Count;
                        ImageCarousel.ScrollTo(_currentIndex, animate: true);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error en carrusel: {ex.Message}");
                }
            });
        };
        _carouselTimer.Start();
    }

    private async void OnStartButtonClicked(object sender, EventArgs e)
    {
        try
        {
            // Detener el carrusel
            _carouselTimer?.Stop();

            // Validar que el botón esté visible y renderizado
            if (StartButton == null || StartButton.Width <= 0 || StartButton.Height <= 0)
            {
                // Si no está listo, navegar sin animación
               await NavigateToLogin();
                return;
            }

            // Animación del botón (con manejo de errores)
            try
            {
                await StartButton.ScaleTo(0.95, 50, Easing.CubicOut);
                await StartButton.ScaleTo(1, 50, Easing.CubicIn);
            }
            catch
            {
                // Si falla la animación, continuar sin ella
            }

            // Fade out de todo (con validaciones)
            var fadeOutTasks = new List<Task>();

            if (CarouselContainer != null && CarouselContainer.IsVisible)
                fadeOutTasks.Add(CarouselContainer.FadeTo(0, 300));

            if (ContentOverlay != null && ContentOverlay.IsVisible)
                fadeOutTasks.Add(ContentOverlay.FadeTo(0, 300));

            if (fadeOutTasks.Any())
                await Task.WhenAll(fadeOutTasks);

            // Navegar al Login
            await NavigateToLogin();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error al navegar: {ex.Message}");

            // Navegar directamente sin animaciones
            await NavigateToLogin();
        }
    }

    private async Task NavigateToLogin()
    {
        try
        {
            await Shell.Current.GoToAsync("///login");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error crítico al navegar: {ex.Message}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _carouselTimer?.Stop();
        _carouselTimer?.Dispose();
    }
}