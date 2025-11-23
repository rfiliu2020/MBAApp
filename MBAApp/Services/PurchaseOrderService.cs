using MBAApp.Models;

namespace MBAApp.Services;

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly HttpClient _httpClient;
    private const string ApiEndpoint = "api/purchase-orders";

    public PurchaseOrderService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
    }

    public async Task<List<PurchaseOrder>> GetAllAsync()
    {
        try
        {
            var orders = await _httpClient.GetFromJsonAsync<List<PurchaseOrder>>(ApiEndpoint);
            return orders ?? new List<PurchaseOrder>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting orders: {ex.Message}");
            throw;
        }
    }

    public async Task<List<PurchaseOrder>> GetByProviderAsync(int providerId)
    {
        try
        {
            var orders = await _httpClient.GetFromJsonAsync<List<PurchaseOrder>>($"{ApiEndpoint}/provider/{providerId}");
            return orders ?? new List<PurchaseOrder>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting orders for provider {providerId}: {ex.Message}");
            throw;
        }
    }

    public async Task<PurchaseOrder?> GetByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<PurchaseOrder>($"{ApiEndpoint}/{id}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting order {id}: {ex.Message}");
            throw;
        }
    }

    public async Task<PurchaseOrder> CreateAsync(PurchaseOrder order)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(ApiEndpoint, order);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PurchaseOrder>() ?? order;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating order: {ex.Message}");
            throw;
        }
    }

    public async Task<PurchaseOrder> UpdateAsync(PurchaseOrder order)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"{ApiEndpoint}/{order.Id}", order);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PurchaseOrder>() ?? order;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating order: {ex.Message}");
            throw;
        }
    }
}
