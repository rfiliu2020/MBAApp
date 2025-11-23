using System.Diagnostics;

namespace MBAApp.ViewModels;
public partial class LoginPageViewModel : ObservableObject
{
    private readonly IAuthenticationService _authService;
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool showPassword = false;

    [ObservableProperty]
    private bool isLoading = false;

    [ObservableProperty]
    private string usernameError = string.Empty;

    [ObservableProperty]
    private bool hasUsernameError = false;

    [ObservableProperty]
    private string passwordError = string.Empty;

    [ObservableProperty]
    private bool hasPasswordError = false;

    [ObservableProperty]
    private string generalError = string.Empty;

    [ObservableProperty]
    private bool hasGeneralError = false;

    public LoginPageViewModel(IAuthenticationService authService, INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void TogglePassword()
    {
        ShowPassword = !ShowPassword;
    }

    [RelayCommand]
    private void FocusPassword()
    {
        // This would focus the password entry in the code-behind
        // You can implement this by calling a method from the Page
    }

    [RelayCommand]
    private async Task Login()
    {
        // Clear previous errors
        ClearErrors();

        // Validate inputs
        if (!ValidateInputs())
        {
            return;
        }

        try
        {
            IsLoading = true;

            // Call authentication service
            var result = await _authService.AuthenticateAsync(Username, Password);

            if (result.IsSuccessful)
            {
                // Navigate to main app
                await _navigationService.NavigateToAsync("///dashboard");
            }
            else
            {
                GeneralError = result.ErrorMessage ?? "Error de autenticación. Por favor, intente nuevamente.";
                HasGeneralError = true;
            }
        }
        catch (Exception ex)
        {
            GeneralError = "Error de conexión. Por favor, verifique su conexión a internet.";
            HasGeneralError = true;
            Debug.WriteLine($"Login error: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool ValidateInputs()
    {
        bool isValid = true;

        // Validate username
        if (string.IsNullOrWhiteSpace(Username))
        {
            UsernameError = "El usuario es requerido.";
            HasUsernameError = true;
            isValid = false;
        }
        else if (Username.Length < 3)
        {
            UsernameError = "El usuario debe tener al menos 3 caracteres.";
            HasUsernameError = true;
            isValid = false;
        }

        // Validate password
        if (string.IsNullOrWhiteSpace(Password))
        {
            PasswordError = "La contraseña es requerida.";
            HasPasswordError = true;
            isValid = false;
        }
        else if (Password.Length < 6)
        {
            PasswordError = "La contraseña debe tener al menos 6 caracteres.";
            HasPasswordError = true;
            isValid = false;
        }

        return isValid;
    }

    private void ClearErrors()
    {
        UsernameError = string.Empty;
        HasUsernameError = false;
        PasswordError = string.Empty;
        HasPasswordError = false;
        GeneralError = string.Empty;
        HasGeneralError = false;
    }
}