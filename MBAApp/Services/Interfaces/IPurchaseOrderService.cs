namespace MBAApp.Services.Interfaces;
public interface IPurchaseOrderService
{
    Task<List<PurchaseOrder>> GetAllAsync();
    Task<List<PurchaseOrder>> GetByProviderAsync(int providerId);
    Task<PurchaseOrder?> GetByIdAsync(int id);
    Task<PurchaseOrder> CreateAsync(PurchaseOrder order);
    Task<PurchaseOrder> UpdateAsync(PurchaseOrder order);
}
