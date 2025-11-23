using MBAApp.Models;

namespace MBAApp.Services;

// ============================================
// SERVICES - IMPLEMENTACIONES
// ============================================
public class ProviderService : IProviderService
{
    private readonly HttpClient _httpClient;
    private const string ApiEndpoint = "api/providers";

    public ProviderService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
    }

    public async Task<List<Provider>> GetAllAsync()
    {
        try
        {
            var providers = await _httpClient.GetFromJsonAsync<List<Provider>>(ApiEndpoint);
            return providers ?? new List<Provider>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting providers: {ex.Message}");
            throw;
        }
    }

    public async Task<Provider?> GetByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<Provider>($"{ApiEndpoint}/{id}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting provider {id}: {ex.Message}");
            throw;
        }
    }

    public async Task<Provider> CreateAsync(Provider provider)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(ApiEndpoint, provider);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Provider>() ?? provider;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating provider: {ex.Message}");
            throw;
        }
    }

    public async Task<Provider> UpdateAsync(Provider provider)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{ApiEndpoint}/{provider.Id}", provider);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Provider>() ?? provider;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating provider: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{ApiEndpoint}/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error deleting provider {id}: {ex.Message}");
            throw;
        }
    }
}
