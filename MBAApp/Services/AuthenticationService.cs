namespace MBAApp.Services;
public class AuthenticationService : IAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly ISecureStorage _secureStorage;
    private const string TokenKey = "auth_token";
    private const string UserIdKey = "user_id";

    public AuthenticationService(HttpClient httpClient, ISecureStorage secureStorage)
    {
        _httpClient = httpClient;
        _secureStorage = secureStorage;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(string username, string password)
    {
        try
        {
            var loginRequest = new { username, password };

            var response = await _httpClient.PostAsJsonAsync(
                "api/auth/login",
                loginRequest);

            if (response.IsSuccessStatusCode)
            {
                var resultString = await response.Content.ReadAsStringAsync();
                var result = System.Text.Json.JsonSerializer.Deserialize<LoginResponse>(resultString);

                // Store token securely
                await _secureStorage.SetAsync(TokenKey, result!.Token);
                await _secureStorage.SetAsync(UserIdKey, result.UserId);

                return new AuthenticationResult
                {
                    IsSuccessful = true,
                    Token = result.Token,
                    UserId = result.UserId
                };
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return new AuthenticationResult
                {
                    IsSuccessful = false,
                    ErrorMessage = "Usuario o contraseña incorrectos."
                };
            }
        }
        catch (HttpRequestException)
        {
            return new AuthenticationResult
            {
                IsSuccessful = false,
                ErrorMessage = "Error de conexión. Por favor, intente nuevamente."
            };
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Authentication error: {ex.Message}");
            return new AuthenticationResult
            {
                IsSuccessful = false,
                ErrorMessage = "Error inesperado. Por favor, intente nuevamente."
            };
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _secureStorage.Remove(TokenKey);
            await _secureStorage.Remove(UserIdKey);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Logout error: {ex.Message}");
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        try
        {
            var token = await _secureStorage.GetAsync(TokenKey);
            return !string.IsNullOrEmpty(token);
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> GetTokenAsync()
    {
        return await _secureStorage.GetAsync(TokenKey) ?? string.Empty;
    }

    private class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
    }
}

// Interface para almacenamiento seguro
public interface ISecureStorage
{
    Task SetAsync(string key, string value);
    Task<string> GetAsync(string key);
    Task Remove(string key);
}

// Implementación usando SecureStorage de MAUI
public class MauiSecureStorage : ISecureStorage
{
    public async Task SetAsync(string key, string value)
    {
        await SecureStorage.SetAsync(key, value);
    }

    public async Task<string> GetAsync(string key)
    {
        return await SecureStorage.GetAsync(key) ?? string.Empty;
    }

    public async Task Remove(string key)
    {
        SecureStorage.Remove(key);
        await Task.CompletedTask;
    }
}