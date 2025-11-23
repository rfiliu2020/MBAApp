namespace MBAApp.Services.Interfaces;


public interface IProductService
{
    Task<List<MBAApp.Models.ProductType>> GetProductTypesAsync();
    Task<ProductType?> GetProductTypeByIdAsync(int id);
}
