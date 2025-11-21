using Anvidha.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Anvidha.Application.Common.IRepositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<Product?> GetBySkuAsync(string sku);
        Task<Product?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetByBrandAsync(int brandId);
        Task<IEnumerable<Product>> GetAvailableProductsAsync();
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task UpdateStockAsync(int productId, int quantity);
    }
}