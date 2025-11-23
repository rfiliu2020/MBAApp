namespace MBAApp.ViewModels.Base;

using System.Linq; // Asegúrate de tener este using para usar FirstOrDefault

public partial class BaseViewModel : ObservableObject
{
    protected readonly INavigationService NavigationService;
    
    [ObservableProperty]
    private bool _isBusy = default;

    [ObservableProperty]
    private bool _isRefreshing;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading = false; // Para el ActivityIndicator del menú

    [ObservableProperty]
    private string _loadingMessage = "Cargando...";

    public BaseViewModel(INavigationService navigationService)
    {
        NavigationService = navigationService;
    }

    // Método para ejecutar con timeout (útil para llamadas a API)
    protected async Task ExecuteWithTimeoutAsync(Func<Task> operation, int timeoutSeconds = 30, string? loadingMessage = null)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            IsLoading = true;

            if (!string.IsNullOrEmpty(loadingMessage))
                LoadingMessage = loadingMessage;

            ErrorMessage = string.Empty;

            // Ejecutar con timeout
            var timeoutTask = Task.Delay(TimeSpan.FromSeconds(timeoutSeconds));
            var operationTask = operation();

            var completedTask = await Task.WhenAny(operationTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                throw new TimeoutException($"La operación tardó más de {timeoutSeconds} segundos.");
            }

            await operationTask; // Asegurar que no haya excepciones
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            await HandleErrorAsync(ex);
        }
        finally
        {
            IsBusy = false;
            IsLoading = false;
        }
    }


    // Método para ejecutar tareas con manejo de errores
    protected async Task ExecuteAsync(Func<Task> operation, bool showLoading = true)
    {
        if (IsBusy)
            return;

        try
        {
            if (showLoading)
                IsBusy = true;

            ErrorMessage = string.Empty;
            await operation();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            await HandleErrorAsync(ex);
        }
        finally
        {
            if (showLoading)
                IsBusy = false;
        }
    }

    // Método para ejecutar tareas con refresh
    protected async Task ExecuteRefreshAsync(Func<Task> operation)
    {
        if (IsRefreshing)
            return;

        try
        {
            IsRefreshing = true;
            ErrorMessage = string.Empty;
            await operation();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            await HandleErrorAsync(ex);
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    // Manejo centralizado de errores
    protected virtual async Task HandleErrorAsync(Exception ex)
    {
        // Log del error
        System.Diagnostics.Debug.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} - {ex.GetType().Name}: {ex.Message}");

        // Log del StackTrace en debug
#if DEBUG
        System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
#endif

        // Mostrar alerta al usuario
        var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (mainPage != null)
        {
            // Mensaje más amigable según el tipo de error
            string userMessage = ex switch
            {
                TimeoutException => "La operación tardó demasiado. Por favor, verifica tu conexión.",
                UnauthorizedAccessException => "No tienes permisos para realizar esta acción.",
                HttpRequestException => "Error de conexión. Verifica tu internet.",
                _ => "Ocurrió un error. Por favor, intenta de nuevo."
            };

            await mainPage.DisplayAlert(
                "Error",
                userMessage,
                "OK");
        }
    }

    // Método para confirmar acciones
    protected async Task<bool> ConfirmAsync(string title, string message)
    {
        var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (mainPage != null)
        {
            return await mainPage.DisplayAlert(
                title,
                message,
                "Sí",
                "No");
        }
        return false;
    }


    // Método para mostrar alertas
    protected async Task ShowAlertAsync(string title, string message)
    {
        var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (mainPage != null)
        {
            await mainPage.DisplayAlert(title, message, "OK");
        }
    }

    // Método para mostrar Toast (si usas CommunityToolkit.Maui)
    protected async Task ShowToastAsync(string message, int durationSeconds = 3)
    {
        try
        {
            var toast = CommunityToolkit.Maui.Alerts.Toast.Make(
                message,
                CommunityToolkit.Maui.Core.ToastDuration.Long);
            await toast.Show();
        }
        catch
        {
            // Fallback a DisplayAlert si Toast falla
            await ShowAlertAsync("Información", message);
        }
    }


    // Métodos virtuales para el ciclo de vida
    public virtual Task OnAppearingAsync()
    {
        return Task.CompletedTask;
    }

    public virtual Task OnDisappearingAsync()
    {
        return Task.CompletedTask;
    }

    // Método virtual para inicializar datos (llamar en OnAppearing de la página)
    public virtual async Task InitializeAsync()
    {
        await Task.CompletedTask;
    }

    // Comando de navegación hacia atrás
    [RelayCommand]
    protected virtual async Task GoBackAsync()
    {
        await NavigationService.GoBackAsync();
    }

    // Comando de refresh (útil para RefreshView)
    [RelayCommand]
    protected virtual async Task RefreshAsync()
    {
        await ExecuteRefreshAsync(async () =>
        {
            await OnAppearingAsync();
        });
    }
}