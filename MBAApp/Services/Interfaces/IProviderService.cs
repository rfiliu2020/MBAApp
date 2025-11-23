using MBAApp.Models;

namespace MBAApp.Services.Interfaces;

// ============================================
// SERVICES - INTERFACES
// ============================================
public interface IProviderService
{
    Task<List<Provider>> GetAllAsync();
    Task<Provider?> GetByIdAsync(int id);
    Task<Provider> CreateAsync(Provider provider);
    Task<Provider> UpdateAsync(Provider provider);
    Task<bool> DeleteAsync(int id);
}
